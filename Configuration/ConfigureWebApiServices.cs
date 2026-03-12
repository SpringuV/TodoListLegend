using System.Text;
using Core.Constants;
using Domain.Interfaces.ServiceInterface;
using Infrastructure.Authorization;
using Infrastructure.Identity;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace TodoListLegend.Configuration
{
    // đây là middleware để cấu hình các service liên quan đến Web API, đặc biệt là authentication/authorization.
    public static class ConfigureWebApiServices // Extension method để cấu hình các service liên quan đến Web API, đặc biệt là authentication/authorization
    {
        public static IServiceCollection AddWebApiServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Identity: quản lý user/role, hash password, SignInManager...
            // AddIdentity tự thêm Cookie auth làm default scheme — cần override lại bên dưới.
            services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<AppIdentityDbContext>() // Sử dụng AppIdentityDbContext để lưu user/role vào database
                .AddDefaultTokenProviders(); // Cung cấp token generator cho các chức năng như reset password, email confirmation...

            // JWT stored in HttpOnly Cookie:
            // - Server tạo JWT sau khi login, lưu vào HttpOnly cookie (JS không đọc được)
            // - Browser tự gửi cookie mỗi request → server đọc JWT từ cookie để xác thực
            // QUAN TRỌNG: AddIdentity đã set default scheme = Cookie (Identity.Application).
            // Phải override lại thành Bearer, nếu không [Authorize] sẽ redirect 302 thay vì trả 401.
            var key = Encoding.ASCII.GetBytes(AuthorizationConstants.JWT_SECRET_KEY);
            services.AddAuthentication(options => // Override default scheme từ Cookie (Identity.Application) sang Bearer (JWT)
            {
                options.DefaultAuthenticateScheme = Constants.JWT_SCHEME; // Xác thực theo scheme Bearer (JWT) thay vì Cookie
                options.DefaultChallengeScheme = Constants.JWT_SCHEME; // Khi auth fail, trả 401 Unauthorized thay vì redirect 302 đến login page
            })
            .AddJwtBearer(Constants.JWT_SCHEME, options =>
            {
                // MapInboundClaims:
                // - Mặc định (true): JwtSecurityTokenHandler sẽ tự động chuyển đổi các claim type ngắn (như "name", "role")
                //   thành các URI dài chuẩn .NET (ClaimTypes.Name, ClaimTypes.Role, v.v.).
                //   Ví dụ: "role" → "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
                // - Khi đặt false: giữ nguyên tên claim trong JWT (ví dụ: "name", "role").
                //   Điều này giúp token ngắn hơn, dễ đọc, và khớp với NameClaimType/RoleClaimType bạn cấu hình bên dưới.
                options.MapInboundClaims = false;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    // ValidateIssuerSigningKey: Bắt buộc token phải có chữ ký hợp lệ (bảo mật).
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),

                    // ValidateIssuer: Có kiểm tra "issuer" trong token không? (ai phát hành token)
                    // Nếu false: chấp nhận mọi issuer.
                    ValidateIssuer = true,
                    ValidIssuer = Constants.JWT_ISSUER, // Phải khớp với Issuer khi tạo token

                    // ValidateAudience: Có kiểm tra "audience" trong token không? (token dành cho ai)
                    // Nếu false: chấp nhận mọi audience.
                    ValidateAudience = false,

                    // NameClaimType: Chỉ định claim nào trong JWT sẽ được dùng làm User.Identity.Name.
                    // Nếu bạn dùng "name" khi tạo token, phải set NameClaimType = "name".
                    NameClaimType = "name",
                    // RoleClaimType: Chỉ định claim nào trong JWT sẽ được dùng cho [Authorize(Roles = ...)].
                    // Nếu bạn dùng "role" khi tạo token, phải set RoleClaimType = "role".
                    RoleClaimType = "role"
                    // "sub" không cần cấu hình ở đây — đọc trực tiếp qua User.Claims.FirstOrDefault(c => c.Type == "sub")
                };
                // Đọc JWT từ HttpOnly cookie thay vì Authorization header
                options.Events = new JwtBearerEvents // Cấu hình sự kiện để đọc token từ cookie
                {
                    OnMessageReceived = context =>
                    {
                        // ưu tiên đọc token từ cookie, nếu không có mới đọc từ header (áp dụng cho mobile app hoặc client gửi token qua header)
                        if (context.Request.Cookies.ContainsKey(ConfigureCookieSettings.IdentifierCookieName))
                        {
                            // Nếu có cookie chứa JWT, lấy token từ cookie
                            context.Token = context.Request.Cookies[ConfigureCookieSettings.IdentifierCookieName];
                        }
                        else
                        {
                            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
                            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
                            {
                                // Nếu có Authorization header và bắt đầu bằng "Bearer ", lấy token từ header
                                // áp dụng cho mobile app hoặc client gửi token qua header
                                context.Token = authHeader.Substring("Bearer ".Length).Trim();
                            }
                        }
                        return Task.CompletedTask;
                    }
                };
            });

            services.AddScoped<ITokenClaimsService, IdentityTokenClaimService>();
            services.AddScoped<IUserAuthService, UserAuthService>(); // Xác thực thông tin đăng nhập người dùng (username/password)

            return services;
        }
    }
}
