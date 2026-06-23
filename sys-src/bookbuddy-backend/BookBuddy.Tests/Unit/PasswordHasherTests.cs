using BookBuddy.Api.Infrastructure;

namespace BookBuddy.Tests.Unit;

public class PasswordHasherTests
{
    [Fact]
    public void Hash_Verify_Roundtrip()
    {
        var hash = PasswordHasher.Hash("correct-horse");
        Assert.True(PasswordHasher.Verify("correct-horse", hash));
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        var hash = PasswordHasher.Hash("correct");
        Assert.False(PasswordHasher.Verify("wrong", hash));
    }

    [Fact]
    public void Verify_TamperedBytes_ReturnsFalse()
    {
        var hash = PasswordHasher.Hash("secret");
        hash[0] ^= 0xFF;
        Assert.False(PasswordHasher.Verify("secret", hash));
    }

    [Fact]
    public void Verify_TooShortArray_ReturnsFalse()
    {
        Assert.False(PasswordHasher.Verify("x", new byte[10]));
    }

    [Fact]
    public void Hash_TwoCallsSamePassword_ProduceDifferentHashes()
    {
        var a = PasswordHasher.Hash("same");
        var b = PasswordHasher.Hash("same");
        Assert.False(a.SequenceEqual(b));
    }
}
