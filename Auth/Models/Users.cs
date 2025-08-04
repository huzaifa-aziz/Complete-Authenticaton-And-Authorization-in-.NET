
using Microsoft.AspNetCore.Identity;

namespace Auth.Models
{
    public class Users : IdentityUser
    {
        public string FullName { get; set; }
    }
}
