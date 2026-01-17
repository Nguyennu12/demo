using Microsoft.AspNetCore.Identity;

namespace IdentityRestDemo.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
