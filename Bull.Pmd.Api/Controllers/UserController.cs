using Bull.Pmd.Api.Authorization;
using Bull.Pmd.Api.Services;
using Bull.Pmd.Business.Interfaces;
using Bull.Pmd.Common.DtoModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bull.Pmd.Api.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserFacades _userFacades;
        private readonly IAuthenticationServices _authenticationServices;

        public UserController(IUserFacades userFacades, IAuthenticationServices authenticationServices)
        {
            _userFacades = userFacades;
            _authenticationServices = authenticationServices;
        }

        [HttpPost("[action]")]
        public IActionResult Authenticate(AuthenticateRequest request)
        {
            var response = _authenticationServices.Authenticate(request);

            return Ok(response);
        }

        [HttpGet("GeneratePassword")]
        [Authorize]
        public async Task<ActionResult> GeneratePassword(string userId, string password)
        {
            var resVal = await _userFacades.GeneratePassword(userId, password);

            return Ok(resVal);
        }
    }
}
