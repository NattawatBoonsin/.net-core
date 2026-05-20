using Microsoft.AspNetCore.Identity;

namespace WebApiDotnet9.Models
{
    public class Users : IdentityUser
    {
        public string FullName { get; set; }    
    }
}
