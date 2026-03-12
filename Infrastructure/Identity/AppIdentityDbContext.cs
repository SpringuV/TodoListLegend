using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Identity
{
    public class AppIdentityDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options) : base(options)
        {
        }

        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Gọi base trước để IdentityDbContext tự cấu hình các bảng mặc định:
            // AspNetUsers, AspNetRoles, AspNetUserRoles, AspNetUserClaims, v.v.
            base.OnModelCreating(builder);

            // ── Quan hệ: ApplicationUser ←→ IdentityUserRole ──────────────
            // Đọc theo hướng: "ApplicationUser có NHIỀU UserRoles,
            //                  mỗi UserRole thuộc về MỘT ApplicationUser"
            //
            //  ApplicationUser          IdentityUserRole<string>
            //  ───────────────          ────────────────────────
            //  Id (PK)       ◄──────── UserId (FK)
            //  UserName                 RoleId
            //  ...                      (bảng AspNetUserRoles)
            //
            builder.Entity<ApplicationUser>()
                // HasMany: "ApplicationUser có NHIỀU UserRoles"
                // → 1 user có thể có nhiều role (Admin, User, Manager...)
                .HasMany(u => u.UserRoles)

                // WithOne(): "mỗi UserRole thuộc về MỘT user"
                // → không truyền lambda vì IdentityUserRole KHÔNG có
                //   navigation property ngược lại (.User) theo mặc định
                //   (nếu có thì viết: .WithOne(ur => ur.User))
                .WithOne()

                // HasForeignKey: cột nào trong IdentityUserRole là khóa ngoại
                .HasForeignKey(ur => ur.UserId)

                // IsRequired: UserId không được null (bắt buộc phải thuộc về 1 user)
                .IsRequired();

            // ── Quan hệ: RefreshToken ←→ ApplicationUser ──────────────────
            // Đọc theo hướng: "RefreshToken thuộc về MỘT ApplicationUser,
            //                  1 ApplicationUser có THỂ có NHIỀU RefreshToken"
            //
            //  RefreshToken             ApplicationUser
            //  ────────────             ───────────────
            //  Id (PK)                  Id (PK)
            //  UserId (FK) ────────►   UserName
            //  Token                   ...
            //  IsRevoked
            //
            builder.Entity<RefreshToken>(entity =>
            {
                // Đảm bảo Token là duy nhất trong DB (không thể có 2 refresh token giống nhau)
                entity.HasIndex(t => t.Token).IsUnique();

                entity
                    // HasOne: "RefreshToken thuộc về MỘT ApplicationUser"
                    // → mỗi refresh token chỉ gắn với 1 user cụ thể
                    .HasOne(t => t.User)

                    // WithMany(): "ApplicationUser có THỂ có NHIỀU RefreshToken"
                    // → không truyền lambda vì ApplicationUser không có
                    //   navigation property ngược lại (.RefreshTokens)
                    //   (nếu có thì viết: .WithMany(u => u.RefreshTokens))
                    .WithMany()

                    // HasForeignKey: cột UserId trong RefreshToken là khóa ngoại
                    .HasForeignKey(t => t.UserId)

                    // OnDelete Cascade: khi xóa User → tự động xóa hết RefreshToken của user đó
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}

/*
 
AspNetUsers          → Thông tin user (Id, UserName, Email...)
AspNetRoles          → Danh sách role (Admin, User, Manager...)
AspNetUserRoles      → User ↔ Role (many-to-many)
AspNetUserClaims     → Claim riêng của từng USER
AspNetRoleClaims     → Claim chung của cả ROLE
AspNetUserLogins     → Đăng nhập qua provider ngoài (Google, Facebook...)
AspNetUserTokens     → Token đặc biệt (reset password, 2FA...)
RefreshTokens        → Bảng tự tạo (lưu refresh token JWT)
__EFMigrationsHistory → Lịch sử migration

- Nguồn claim đến từ đâu:
 AspNetRoleClaims     → Gắn vào Role → tất cả user có Role đó đều có claim này
                       VD: Role "Admin" → claim "permission"="todo.delete"

AspNetUserClaims     → Gắn trực tiếp vào User → chỉ user đó có
                       VD: user "john" → claim "level"="senior"

JWT token            → Chứa cả Role claims + User claims + RoleClaims
                       → Middleware đọc từ token, không cần query DB mỗi request

-------------- Luồng hoàn chỉnh khi dùng cả Role + Claim: ---------------------
Login
  │
  ├─ UserAuthService.ValidateCredentials()
  │    └─ Lấy roles + user claims + role claims
  │
  ├─ IdentityTokenClaimService.GetTokenAsync()
  │    └─ Nhét tất cả vào JWT payload:
  │         { "role": "Admin",
  │           "permission": "todo.delete",   ← từ RoleClaims
  │           "level": "senior" }            ← từ UserClaims
  │
Request đến API
  │
  ├─ JwtBearer middleware đọc JWT → populate HttpContext.User
  │
  └─ [Authorize(Policy = "SeniorAdmin")]
       └─ Kiểm tra: role Admin? ✅ + claim delete? ✅ + claim senior? ✅
            → Cho qua ✅ hoặc 403 Forbidden ❌
 */