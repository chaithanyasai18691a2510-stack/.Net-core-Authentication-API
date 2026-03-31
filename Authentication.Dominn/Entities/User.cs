using Microsoft.AspNetCore.Identity;

namespace Authentication.Dominn.Entities;

public class User : IdentityUser<Guid>  // here we are stating that primarykey of type Guid
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiresUtc { get; set; }

    public static User Create(string email, string firstName, string lastName)
    {
        return new User()
        {
            Email = email,
            UserName = email,
            FirstName = firstName,
            LastName = lastName
        };
    }

    public override string ToString()
    {
        return FirstName + " " + LastName;
    }
}