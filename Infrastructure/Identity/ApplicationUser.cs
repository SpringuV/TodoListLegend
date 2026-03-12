using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser
    {
        // Navigation property → cho phép ThenInclude roles trong 1 query
        // thay vì gọi GetRolesAsync riêng (thêm 1 DB roundtrip)
        public ICollection<IdentityUserRole<string>> UserRoles { get; set; } = [];
    }
}
