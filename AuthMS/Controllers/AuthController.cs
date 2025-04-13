using Application.Dtos.Request;
using Application.Dtos.Response;
using Application.Exceptions;
using Application.Interfaces.IServices.IAuthServices;
using Application.UseCase.AuthServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthMS.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IPasswordResetService _passwordResetService;
        private readonly ILoginService _loginService;
        private readonly ILogoutService _logoutService;

        public AuthController(IPasswordResetService passwordResetService, ILoginService loginService, ILogoutService logoutService)
        {
            _passwordResetService = passwordResetService;
            _loginService = loginService;
            _logoutService = logoutService;
        }



        /// <summary>
        /// Login the user with email and password.
        /// </summary>
        /// <param name="request"> The request object containing the email and password.</param>
        /// <response code="200">Success</response>
        [AllowAnonymous]
        [HttpPost("Login")]
        [ProducesResponseType(typeof(GenericResponse), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            try
            {
                var result = await _loginService.Login(request);
                return new JsonResult(result) { StatusCode = 200 };
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiError { Message = ex.Message });
            }
        }


        /// <summary>
        /// Logout the user by invalidating the refresh token.
        /// </summary>
        /// <param name="request"> The request object containing the refresh token.</param>
        /// <response code="200">Success</response>
        [Authorize]
        [HttpPost("Logout")]
        [ProducesResponseType(typeof(GenericResponse), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        public async Task<IActionResult> Logout(LogoutRequest request)
        {
            try
            {
                var result = await _logoutService.Logout(request);
                return new JsonResult(result) { StatusCode = 200 };
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiError { Message = ex.Message });
            }
        }


        /// <summary>
        /// Change the password of the authenticated user.
        /// </summary> 
        /// <param name="request">The request object containing the current and new password.</param>
        /// <response code="200">Success</response> 
        [Authorize]
        [HttpPost("ChangePassword")]
        [ProducesResponseType(typeof(GenericResponse), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        public async Task<IActionResult> ChangePassword(PasswordChangeRequest request)
        {
            try
            {
                var result = await _passwordResetService.ChangePassword(request);
                return new JsonResult(result) { StatusCode = 200 };
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiError { Message = ex.Message });
            }
        }
    }
}
