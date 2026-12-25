using HairSaloon.Application.Common.Security;
using HairSaloon.Application.Users.Queries;
using HairSaloon.Domain.Entities;

namespace HairSaloon.Tests;

public class PasswordTests
{
    [Fact]
    public void Hashed_password_verifies_and_wrong_password_does_not()
    {
        var hash = PasswordHelper.Hash("correct-horse");

        Assert.True(PasswordHelper.Verify(hash, "correct-horse", out var needsRehash));
        Assert.False(needsRehash);
        Assert.False(PasswordHelper.Verify(hash, "wrong", out _));
    }

    [Fact]
    public async Task Legacy_plain_text_login_is_upgraded_to_a_hash()
    {
        using var h = new Harness();
        h.Db.Users.Add(new User
        {
            UserName = "legacy",
            EmailAddress = "legacy@example.com",
            PhoneNumber = "+923001234567",
            Name = "Legacy",
            Password = "plain-old",
        });
        await h.Db.SaveChangesAsync();

        var result = await new GetUserByLoginQueryHandler(h.UnitOfWork, h.Mapper)
            .Handle(new GetUserByLoginQuery { EmailAddress = "legacy@example.com", Password = "plain-old" }, default);

        Assert.NotNull(result);
        var stored = h.Db.Users.Single(u => u.EmailAddress == "legacy@example.com").Password;
        Assert.NotEqual("plain-old", stored);
        Assert.True(PasswordHelper.Verify(stored, "plain-old", out var needsRehash));
        Assert.False(needsRehash);
    }
}
