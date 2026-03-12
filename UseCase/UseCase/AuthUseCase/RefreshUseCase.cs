using Domain.Interfaces.ServiceInterface;

namespace Application.UseCase.AuthUseCase
{
    /// <summary>
    /// Orchestrate luồng làm mới token (rotation):
    /// Refresh token cũ bị thu hồi, cặp token mới được cấp phát.
    /// </summary>
    public class RefreshUseCase
    {
        private readonly ITokenClaimsService _tokenClaimsService;

        public RefreshUseCase(ITokenClaimsService tokenClaimsService)
        {
            _tokenClaimsService = tokenClaimsService;
        }

        /// <summary>
        /// Trả về TokenResult mới nếu refresh token hợp lệ, null nếu không hợp lệ hoặc đã hết hạn.
        /// </summary>
        public async Task<TokenResult?> ExecuteAsync(string refreshToken)
        {
            return await _tokenClaimsService.RefreshAsync(refreshToken);
        }
    }
}
