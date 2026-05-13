using Bull.Pmd.Business.Interfaces;
using Bull.Pmd.Common.Utils;

namespace Bull.Pmd.Api.Authorization
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, IUserServices userServices, IJwtUtils jwtUtils)
        {
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var tokenInfo = jwtUtils.ValidateJwtToken(token ?? "");
            if (tokenInfo != null && tokenInfo.UserId != null)
            {
                context.Items["User"] = tokenInfo;
            }

            await _next(context);
        }
    }
}
