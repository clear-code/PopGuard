namespace PopGuard;

/// <summary>Shape of one rule in JSON (raw strings).</summary>
internal sealed class RuleEntry
{
    public bool Enabled { get; set; } = true;
    public string? Process { get; set; }
    public string? Title { get; set; }
    public string? Class { get; set; }
    public string? Hide { get; set; }

    // When true, windows matching this rule are NEVER suppressed ("allow"/exclusion rule).
    // Because the first matching rule wins, place an exclude rule above broader rules to carve out
    // exceptions (e.g. exclude a specific title, then suppress everything else with process "*").
    public bool Exclude { get; set; }

    // Whether to target only topmost (TOPMOST) windows. When false the rule also targets non-TOPMOST
    // windows, but only at the moment they appear (are shown) while suppression is active, so windows
    // that were already open — or that the user brings back to the front — are left alone.
    // Ignored for exclude rules: an exclude rule always applies, TOPMOST or not.
    public bool TopMostOnly { get; set; } = true;

    // When true, windows matching this rule are suppressed even if they look like a modal/dialog
    // (normally skipped so the app does not appear stuck). Use only for apps whose "dialogs" are
    // really notifications; a real modal pushed back leaves its owner disabled until it is restored.
    public bool SuppressModal { get; set; }
}
