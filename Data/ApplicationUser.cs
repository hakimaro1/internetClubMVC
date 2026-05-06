using Microsoft.AspNetCore.Identity;

namespace InternetClub.MVC.Data;

public sealed class ApplicationUser : IdentityUser
{
    public int? StuffId { get; set; }
}


