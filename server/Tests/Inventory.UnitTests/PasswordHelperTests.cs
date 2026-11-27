using Inventory.Core.Security;

namespace Inventory.UnitTests;

public sealed class PasswordHelperTests
{
    [Fact]
    public void HashAndVerify_RoundTripsPassword()
    {
        var hash = PasswordHelper.Hash("correct horse battery staple");

        Assert.True(PasswordHelper.Verify("correct horse battery staple", hash));
        Assert.False(PasswordHelper.Verify("wrong password", hash));
    }

    [Fact]
    public void Verify_ReturnsFalseForMalformedHash()
    {
        Assert.False(PasswordHelper.Verify("password", "not-a-valid-hash"));
    }
}
