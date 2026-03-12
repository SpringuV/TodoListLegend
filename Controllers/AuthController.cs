using Application.DTOs.Auth;
using Application.UseCase.AuthUseCase;
using Domain.Interfaces.ServiceInterface;
using Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListLegend.Configuration;
namespace TodoListLegend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    // các usecase này được đăng ký trong DI container ở Program.cs, sẽ được inject tự động vào constructor
    private readonly LoginUseCase _loginUseCase;
    private readonly RefreshUseCase _refreshUseCase;
    private readonly LogoutUseCase _logoutUseCase;

    public AuthController(
        LoginUseCase loginUseCase,
        RefreshUseCase refreshUseCase,
        LogoutUseCase logoutUseCase)
    {
        _loginUseCase = loginUseCase;
        _refreshUseCase = refreshUseCase;
        _logoutUseCase = logoutUseCase;
    }

    /// <summary>
    /// Đăng nhập: tạo access token (JWT ngắn hạn) + refresh token (dài hạn),
    /// lưu vào 2 HttpOnly cookie riêng biệt.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var tokens = await _loginUseCase.ExecuteAsync(request.UserName, request.Password);
        if (tokens is null)
            return Unauthorized(new LoginResponse("Tên đăng nhập hoặc mật khẩu không đúng."));

        SetTokenCookies(tokens);
        return Ok(new LoginResponse("Đăng nhập thành công."));
    }

    /// <summary>
    /// Cấp lại access token mới bằng refresh token (token rotation).
    /// Refresh token cũ bị hủy ngay, cặp token mới được cấp phát.
    /// </summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh()
    {
        var refreshToken = Request.Cookies[ConfigureCookieSettings.RefreshTokenCookieName];
        if (string.IsNullOrEmpty(refreshToken))
            return Unauthorized(new { message = "Refresh token không tồn tại." });

        var tokens = await _refreshUseCase.ExecuteAsync(refreshToken);
        if (tokens is null)
            return Unauthorized(new { message = "Refresh token không hợp lệ hoặc đã hết hạn." });

        SetTokenCookies(tokens);
        return Ok(new { message = "Token đã được làm mới." });
    }

    [HttpGet("me")]
    [Authorize(Policy = Constants.POLICY_ADMIN_OR_USER)]
    public IActionResult AboutMe()
    {
        // "sub" = userId (chuẩn JWT subject), "name" = userName, "role" = roles
        // Các claim này được JWT middleware giải mã từ token và gán vào HttpContext.User
        var userId = User.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
        var userName = User.Identity?.Name; // đọc từ claim "name" (NameClaimType = "name")
        var roles = User.Claims
            .Where(c => c.Type == "role")
            .Select(c => c.Value);

        // Kiểm tra xem userId và userName có tồn tại không (vì endpoint đã được authorize)
        if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(userName))
            return Unauthorized(new { message = "Thông tin người dùng không hợp lệ." });

        return Ok(new AboutMeResponse(userId, userName, roles));
    }
    /// <summary>
    /// Đăng xuất: hủy refresh token trong DB và xóa cả 2 cookie.
    /// </summary>
    [HttpPost("logout")]
    [Authorize(Policy = Constants.POLICY_ADMIN_OR_USER)]
    public async Task<IActionResult> Logout()
    {
        var refreshToken = Request.Cookies[ConfigureCookieSettings.RefreshTokenCookieName];
        await _logoutUseCase.ExecuteAsync(refreshToken);

        Response.Cookies.Delete(ConfigureCookieSettings.IdentifierCookieName);
        // Phải chỉ định đúng Path khi xóa cookie, trùng với Path lúc tạo cookie trong SetTokenCookies.
        // Nếu Path không khớp, browser sẽ coi đây là 2 cookie khác nhau → cookie gốc không bị xóa.
        Response.Cookies.Delete(ConfigureCookieSettings.RefreshTokenCookieName, new CookieOptions
        {
            Path = "/api/auth"
        });

        return Ok(new { message = "Đăng xuất thành công." });
    }

    /// <summary>
    /// Đăng nhập cho Mobile: trả token trực tiếp trong response body.
    /// Mobile tự lưu token (Keychain/Keystore) và gửi qua Authorization header.
    /// Không set cookie vì mobile không dùng cookie như browser.
    /// </summary>
    [HttpPost("mobile/login")]
    [AllowAnonymous]
    public async Task<IActionResult> MobileLogin([FromBody] LoginRequest request)
    {
        var tokens = await _loginUseCase.ExecuteAsync(request.UserName, request.Password);
        if (tokens is null)
            return Unauthorized(new { message = "Tên đăng nhập hoặc mật khẩu không đúng." });

        // Trả token trong body để mobile lưu trữ an toàn (Keychain/Keystore)
        return Ok(new
        {
            accessToken = tokens.AccessToken,
            refreshToken = tokens.RefreshToken
        });
    }

    /// <summary>
    /// Refresh token cho Mobile: nhận refreshToken từ body, trả cặp token mới.
    /// </summary>
    [HttpPost("mobile/refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> MobileRefresh([FromBody] MobileRefreshRequest request)
    {
        var tokens = await _refreshUseCase.ExecuteAsync(request.RefreshToken);
        if (tokens is null)
            return Unauthorized(new { message = "Refresh token không hợp lệ hoặc đã hết hạn." });

        return Ok(new
        {
            accessToken = tokens.AccessToken,
            refreshToken = tokens.RefreshToken
        });
    }

    /// <summary>
    /// Logout cho Mobile: nhận refreshToken từ body để revoke trong DB.
    /// </summary>
    [HttpPost("mobile/logout")]
    [Authorize(Policy = "AdminOrUser")]
    public async Task<IActionResult> MobileLogout([FromBody] MobileRefreshRequest request)
    {
        await _logoutUseCase.ExecuteAsync(request.RefreshToken);
        return Ok(new { message = "Đăng xuất thành công." });
    }

    // ── Private helpers ──────────────────────────────────────────────

    private void SetTokenCookies(TokenResult tokens)
    {
        // Access token: ngắn hạn (1h), xác thực mỗi request
        Response.Cookies.Append(ConfigureCookieSettings.IdentifierCookieName, tokens.AccessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddHours(Constants.TOKEN_EXPIRE_HOURS)
        });

        // Refresh token: dài hạn (7 ngày), chỉ gửi đến các endpoint trong /api/auth (refresh + logout)
        // Path=/api/auth thay vì /api/auth/refresh để logout cũng nhận được cookie và revoke trong DB.
        Response.Cookies.Append(ConfigureCookieSettings.RefreshTokenCookieName, tokens.RefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddDays(Constants.REFRESH_TOKEN_EXPIRE_DAYS),
            Path = "/api/auth"
        });
    }
}

