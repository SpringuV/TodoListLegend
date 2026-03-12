namespace Domain.Interfaces.ServiceInterface
{
    /// <summary>
    /// DTO chứa thông tin user đã xác thực.
    /// Trả về đủ thông tin (Id, UserName, Roles) để tạo JWT mà không cần query DB thêm lần 2.
    /// Dùng record thay vì ApplicationUser (Infrastructure) để Core layer không phụ thuộc Infrastructure.
    /// </summary>
    public record ValidateUser(string Id, string UserName, IReadOnlyList<string> Roles);

    /// <summary>
    /// Abstraction xác thực thông tin đăng nhập người dùng.
    /// Tách biệt khỏi ITokenClaimsService (Single Responsibility):
    /// - IUserAuthService    → xác thực identity (user/password)
    /// - ITokenClaimsService → quản lý token (tạo, xoay vòng, thu hồi)
    /// </summary>
    public interface IUserAuthService
    {
        /// <summary>
        /// Xác thực username/password.
        /// Trả về ValidateUser (Id, UserName, Roles) nếu hợp lệ, null nếu sai.
        /// Roles được load sẵn để tránh query DB lần 2 khi tạo token.
        /// </summary>
        Task<ValidateUser?> ValidateCredentialsAsync(string userName, string password);
    }
}
