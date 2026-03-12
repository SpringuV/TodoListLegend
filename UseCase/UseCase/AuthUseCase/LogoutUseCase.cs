using Domain.Interfaces.ServiceInterface;

namespace Application.UseCase.AuthUseCase
{
    /// <summary>
    /// Orchestrate luồng đăng xuất:
    /// Thu hồi refresh token trong DB để vô hiệu hóa session phía server.
    /// </summary>
    public class LogoutUseCase
    {
        private readonly ITokenClaimsService _tokenClaimsService;

        public LogoutUseCase(ITokenClaimsService tokenClaimsService)
        {
            _tokenClaimsService = tokenClaimsService;
        }

        /// <summary>
        /// Thu hồi refresh token trong DB. Không làm gì nếu token null hoặc rỗng.
        /// </summary>
        public async Task ExecuteAsync(string? refreshToken)
        {
            if (!string.IsNullOrEmpty(refreshToken))
                await _tokenClaimsService.RevokeAsync(refreshToken);
        }
    }
}
