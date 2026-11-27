using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string FullName { get; set; } = default!;
        public string PreferredLanguage { get; set; } = "en";
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }


    }
}