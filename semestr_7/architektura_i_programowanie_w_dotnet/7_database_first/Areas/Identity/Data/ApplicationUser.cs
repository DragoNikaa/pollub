using Microsoft.AspNetCore.Identity;

namespace _7_database_first.Areas.Identity.Data;

public class ApplicationUser : IdentityUser
{
    public long CustomerId { get; set; }
}