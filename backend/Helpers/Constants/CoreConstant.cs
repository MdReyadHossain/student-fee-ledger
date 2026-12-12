namespace backend.Helpers.Constants
{
    public class CoreConstant
    {
        public const string DB_CONNECTION_STRING = "DatabaseInfo";

        public const string ENV_DB_HOST = "DB_HOST";
        public const string ENV_DB_NAME = "DB_NAME";
        public const string ENV_DB_USER = "DB_USER";
        public const string ENV_DB_PASS = "DB_PASS";
        public const string ENV_CLOUDINARY_CLOUD_NAME = "CLOUDINARY_CLOUD_NAME";
        public const string ENV_CLOUDINARY_API_KEY = "CLOUDINARY_API_KEY";
        public const string ENV_CLOUDINARY_API_SECRET = "CLOUDINARY_API_SECRET";
        public const string ENV_SSLCOMMERZ_STORE_ID = "SSLCOMMERZ_STORE_ID";
        public const string ENV_SSLCOMMERZ_STORE_PASS = "SSLCOMMERZ_STORE_PASSWORD";
        public const string ENV_SSLCOMMERZ_BASE_URL = "SSLCOMMERZ_BASE_URL";
        public const string ENV_SMTP_EMAIL_ADDRESS = "SMTP_EMAIL_ADDRESS";
        public const string ENV_SMTP_HOST = "SMTP_EMAIL_HOST";
        public const string ENV_SMTP_PASSWORD = "SMTP_EMAIL_PASSWORD";
        public const string ENV_SMTP_PORT = "SMTP_EMAIL_PORT";
        public const string ENV_FRONT_END_BASE_URL = "FRONT_END_BASE_URL";

        public const string CONFIG_SMTP_EMAIL = "SMTP_EMAIL_PORT";

        public const string CONFIG_JWT_ISSUER = "JwtConfig:Issuer";
        public const string CONFIG_JWT_AUDIENCE = "JwtConfig:Audience";
        public const string CONFIG_JWT_KEY = "JwtConfig:Key";
        public const string CONFIG_JWT_VALIDITY = "JwtConfig:TokenValidityMins";

        public const int PER_PAGE_ITEMS = 10;

        public const int RESPONSE_OK = 200;
        public const int RESPONSE_CREATED = 201;
        public const int RESPONSE_ERROR = 400;
        public const int RESPONSE_FORBIDDEN = 403;
        public const int RESPONSE_UNAUTHORIZE = 401;
        public const int RESPONSE_NOT_FOUND = 404;
        public const int RESPONSE_CONFLICT = 409;
        public const int RESPONSE_UNPROCESSABLE = 422;
        public const int RESPONSE_INTERNAL_ERROR = 500;
    }
}
