using BlazorWithIdentity.Data.Enums;
using Microsoft.AspNetCore.Identity;

namespace BlazorWithIdentity.Data;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public DateOnly? Birthdate { get; set; }
    public Gender? Gender { get; set; } = Enums.Gender.Belirtilmemiş;
    public string? FullName => Name +" "+Surname;
}


