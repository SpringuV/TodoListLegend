using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Authorization
{
    public class Constants
    {
        public const string JWT_ISSUER = "spring-uv-19";
        public const string ADMINISTRATORS = "Administrators";
        public const string USERS = "Users";
        public const string POLICY_USER_ONLY = "UserOnly";
        public const string POLICY_ADMIN_ONLY = "AdminOnly";
        public const string POLICY_ADMIN_OR_USER = "AdminOrUser";

        // Tên scheme JWT dùng cho DefaultAuthenticateScheme và DefaultChallengeScheme
        // Đổi ở đây nếu muốn đổi toàn bộ hệ thống
        public const string JWT_SCHEME = "Bearer";

        // Access token: ngắn hạn, chứa claims, xác thực mỗi request
        public const int TOKEN_EXPIRE_HOURS = 1;

        // Refresh token: dài hạn, chỉ dùng để lấy access token mới, lưu trong DB
        public const int REFRESH_TOKEN_EXPIRE_DAYS = 7;
    }
}
