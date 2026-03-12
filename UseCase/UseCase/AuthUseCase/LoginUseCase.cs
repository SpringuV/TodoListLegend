using Domain.Interfaces.ServiceInterface;

namespace Application.UseCase.AuthUseCase
{
    /// <summary>
    /// Orchestrate luồng đăng nhập:
    /// 1. Xác thực thông tin đăng nhập qua IUserAuthService.
    /// 2. Tạo cặp access token + refresh token qua ITokenClaimsService.
    /// </summary>
    public class LoginUseCase
    {
        private readonly IUserAuthService _userAuthService;
        private readonly ITokenClaimsService _tokenClaimsService;

        public LoginUseCase(IUserAuthService userAuthService, ITokenClaimsService tokenClaimsService)
        {
            _userAuthService = userAuthService;
            _tokenClaimsService = tokenClaimsService;
        }

        /// <summary>
        /// Trả về TokenResult nếu đăng nhập thành công, null nếu sai thông tin.
        /// </summary>
        public async Task<TokenResult?> ExecuteAsync(string userName, string password)
        {
            // 1 lần query DB: validate + load roles → truyền thẳng vào GetTokenAsync
            // Tránh FindByName lần 2 bên trong GetTokenAsync
            var validatedUser = await _userAuthService.ValidateCredentialsAsync(userName, password);
            if (validatedUser is null)
                return null;

            return await _tokenClaimsService.GetTokenAsync(validatedUser);
        }
    }
}

