namespace Application.DTOs.Auth
{
    /// <summary>
    /// Request body cho mobile refresh/logout — mobile tự quản lý refresh token,
    /// gửi trực tiếp trong body thay vì cookie.
    /// </summary>
    public record MobileRefreshRequest(string RefreshToken); // record để dễ dàng serialize/deserialize JSON,
                                                             // có thể dùng class nếu cần thêm logic sau này
}
