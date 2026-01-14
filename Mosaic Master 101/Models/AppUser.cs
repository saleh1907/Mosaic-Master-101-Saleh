using Microsoft.AspNetCore.Identity;

namespace Mosaic_Master_101.Models;

public class AppUser:IdentityUser
{
    public string FullName { get; set; } = string.Empty;

}
