using System.Diagnostics;
using System.Text;

namespace PopGuard;

/// <summary>
/// Win32 helper for enumerating top-level windows and getting their info.
/// EnumWindows returns all top-level windows the OS knows about, so it also catches no-activate popups.
/// </summary>
internal static class Win32Windows
{
    // A top-level window smaller than this (in pixels) is treated as an auxiliary/hidden helper
    // window and not reported.
    private const int MinReasonableWidth = 40;
    private const int MinReasonableHeight = 20;

    // Win32 window class names are at most 256 characters.
    private const int MaxClassNameLength = 256;

    /// <summary>Enumerate the handles of visible top-level windows.</summary>
    public static List<IntPtr> EnumerateVisibleTopLevel()
    {
        var list = new List<IntPtr>();

        // EnumWindows is synchronous, so keeping the callback in a local is sufficient.
        NativeMethods.EnumWindows((hwnd, _) =>
        {
            if (NativeMethods.IsWindowVisible(hwnd))
            {
                list.Add(hwnd);
            }
            return true;
        }, IntPtr.Zero);

        return list;
    }

    /// <summary>Filter out very small / unsized windows (e.g. auxiliary hidden helper windows).</summary>
    public static bool IsReasonableSize(IntPtr hwnd)
    {
        if (!NativeMethods.GetWindowRect(hwnd, out NativeMethods.RECT r))
        {
            return false;
        }
        return (r.Right - r.Left) >= MinReasonableWidth && (r.Bottom - r.Top) >= MinReasonableHeight;
    }

    public static string ProcessName(IntPtr hwnd)
    {
        NativeMethods.GetWindowThreadProcessId(hwnd, out uint pid);
        return ProcessName((int)pid);
    }

    /// <summary>Process name for a known process id (callers that already have the pid).</summary>
    public static string ProcessName(int pid)
    {
        if (pid == 0)
        {
            return string.Empty;
        }

        try
        {
            using var proc = Process.GetProcessById(pid);
            return proc.ProcessName;
        }
        catch
        {
            return string.Empty;
        }
    }

    public static string Title(IntPtr hwnd)
    {
        int len = NativeMethods.GetWindowTextLength(hwnd);
        if (len <= 0)
        {
            return string.Empty;
        }

        var sb = new StringBuilder(len + 2);
        NativeMethods.GetWindowText(hwnd, sb, sb.Capacity);
        return sb.ToString();
    }

    public static string ClassName(IntPtr hwnd)
    {
        var sb = new StringBuilder(MaxClassNameLength);
        int n = NativeMethods.GetClassName(hwnd, sb, sb.Capacity);
        return n > 0 ? sb.ToString() : string.Empty;
    }

    /// <summary>Whether the window currently has the TOPMOST extended style.</summary>
    public static bool IsTopMost(IntPtr hwnd)
        => (NativeMethods.GetWindowLong(hwnd, NativeMethods.GWL_EXSTYLE) & NativeMethods.WS_EX_TOPMOST) != 0;

    /// <summary>
    /// Decide whether a window is likely a modal/dialog, using several signals (behavior, style, class).
    /// For enterprise safety ("never push a real dialog back"), any single match marks it as modal.
    /// <paramref name="reason"/> returns the matched signal (for diagnostics).
    ///
    /// - Owner disabled: during modality the owner's other windows are disabled (strongest behavioral signal)
    /// - WS_EX_DLGMODALFRAME: a dialog with a modal frame
    /// - Class "#32770": the standard Win32 dialog box (from MessageBox / DialogBox)
    /// </summary>
    public static bool IsLikelyModal(IntPtr hwnd, string className, out string reason)
    {
        IntPtr owner = NativeMethods.GetWindow(hwnd, NativeMethods.GW_OWNER);
        if (owner != IntPtr.Zero && !NativeMethods.IsWindowEnabled(owner))
        {
            reason = "owner disabled";
            return true;
        }

        if ((NativeMethods.GetWindowLong(hwnd, NativeMethods.GWL_EXSTYLE) & NativeMethods.WS_EX_DLGMODALFRAME) != 0)
        {
            reason = "modal frame (WS_EX_DLGMODALFRAME)";
            return true;
        }

        if (className == "#32770")
        {
            reason = "standard dialog class (#32770)";
            return true;
        }

        reason = string.Empty;
        return false;
    }

    /// <summary>Log fragment for the modal state, e.g. "modal=True (owner disabled)" or "modal=False".</summary>
    public static string ModalLabel(bool isModal, string reason)
        => isModal ? $"modal=True ({reason})" : "modal=False";
}
