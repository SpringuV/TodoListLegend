namespace Domain.Interfaces.ServiceInterface
{
    /// <summary>
    /// Kết quả sau khi đăng nhập hoặc refresh token.
    /// </summary>
    public record TokenResult(string AccessToken, string RefreshToken);

    public interface ITokenClaimsService
    {
        /// <summary>
        /// Tạo cặp access + refresh token từ ValidateUser đã xác thực.
        /// Nhận ValidateUser thay vì string userName để tránh query DB lần 2 (roles đã có sẵn).
        /// </summary>
        Task<TokenResult> GetTokenAsync(ValidateUser user);

        /// <summary>
        /// Xác thực refresh token từ cookie, tạo cặp token mới (rotation).
        /// Refresh token cũ bị revoke, token mới được lưu vào DB.
        /// Trả null nếu token không hợp lệ hoặc đã hết hạn.
        /// </summary>
        Task<TokenResult?> RefreshAsync(string refreshToken);

        /// <summary>
        /// Thu hồi refresh token khi đăng xuất.
        /// </summary>
        Task RevokeAsync(string refreshToken);
    }
}
