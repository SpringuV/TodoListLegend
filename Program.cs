using Infrastructure.Authorization;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using TodoListLegend.Configuration;
using TodoListLegend.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.AddConsole();
builder.Configuration.AddEnvironmentVariables();

// Configure database depending on environment
if (builder.Environment.IsDevelopment() || builder.Environment.EnvironmentName == "Docker")
{
    Infrastructure.Dependencies.ConfigureServices(builder.Configuration, builder.Services);
}
else
{
    // TODO: in production
}

builder.Services.AddDomainServices(builder.Configuration);
builder.Services.AddWebApiServices(builder.Configuration);

// Global policy: tất cả endpoint đều cần đăng nhập mặc định.
// Chỉ cần thêm [AllowAnonymous] cho các endpoint public (login, register, v.v.)
builder.Services.AddControllers(options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new AuthorizeFilter(policy));
});

builder.Services.AddAuthorization(options =>
{
    // Có thể thêm policy tùy chỉnh ở đây nếu cần, ví dụ:
    options.AddPolicy(Constants.POLICY_ADMIN_ONLY, policy => policy.RequireRole(Constants.ADMINISTRATORS));
    options.AddPolicy(Constants.POLICY_USER_ONLY, policy => policy.RequireRole(Constants.USERS));
    options.AddPolicy(Constants.POLICY_ADMIN_OR_USER, policy => policy.RequireRole(Constants.ADMINISTRATORS, Constants.USERS));
});

//// Program.cs
//options.AddPolicy("SeniorAdmin",
//    p => p
//        .RequireRole("Administrators")              // phải có role Admin
//        .RequireClaim("permission", "todo.delete")  // VÀ có claim delete
//        .RequireClaim("level", "senior"));          // VÀ có claim level=senior

//options.AddPolicy("AnyManager",
//    p => p.RequireAssertion(ctx =>
//        ctx.User.IsInRole("Administrators") ||      // role Admin
//        ctx.User.IsInRole("Manager") ||             // HOẶC role Manager
//        ctx.User.HasClaim("permission", "manage")   // HOẶC có claim manage
//    ));

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

// Seed database
using (var scope = app.Services.CreateScope()) // Tạo một scope DI mới để lấy các service cần thiết (DbContext, UserManager, RoleManager).
{
    // để thao tác với database (migrate, truy vấn, thêm dữ liệu).
    var identityDbContext = scope.ServiceProvider.GetRequiredService<AppIdentityDbContext>();
    // Lấy các service quản lý user/role của ASP.NET Identity.
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    /*
     •	Tạo role mặc định (Admin, User...) nếu chưa có.
     •	Tạo user mặc định (admin, user...) nếu chưa có.
     •	Gán user vào role.
     •	(Có thể thêm dữ liệu mẫu khác nếu muốn.)
    */
    await AppIdentityDbContextSeed.SeedAsync(identityDbContext, userManager, roleManager);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
