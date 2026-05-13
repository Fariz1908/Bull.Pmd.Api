using Bull.Pmd.Common.AppModels;

namespace Bull.Pmd.Common.DtoModels
{
    public class AuthenticateResponse
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;

        public AuthenticateResponse(UserAuth user, string token)
        {
            UserId = user.UserId;
            FullName = user.FullName;

            Token = token;
        }
    }
}
