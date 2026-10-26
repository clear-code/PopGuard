using PopGuard;
using Xunit;

namespace PopGuard.Tests;

public class Win32WindowsTests
{
    [Fact]
    public void ModalLabel_Modal_IncludesReason()
        => Assert.Equal("modal=True (owner disabled)", Win32Windows.ModalLabel(true, "owner disabled"));

    [Fact]
    public void ModalLabel_NotModal_OmitsReason()
        => Assert.Equal("modal=False", Win32Windows.ModalLabel(false, string.Empty));
}
