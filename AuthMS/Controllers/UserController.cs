using Application.Dtos.Request;
using Application.Dtos.Response;
using Application.Exceptions;
using Application.Interfaces.IServices.IUserServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthMS.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserPostServices _userPostService;

        public UserController(IUserPostServices userPostService)
        {
            _userPostService = userPostService;
        }

        /// <summary>
        /// Creates a new user with the provided details.
        /// </summary> 
        /// <param name="request">The details of the user to be created.</param>
        /// <response code="201">Success</response>
        [HttpPost("/api/v1/Auth/Register")]
        [ProducesResponseType(typeof(UserResponse), 201)]
        [ProducesResponseType(typeof(ApiError), 400)]
        public async Task<IActionResult> RegisterUser(UserRequest request)
        {
            try
            {
                var result = await _userPostService.Register(request);
                return new JsonResult(result) { StatusCode = 201 };
            }
            catch (FluentValidation.ValidationException ex)
            {
                return BadRequest(ex.Errors);
            }
        }
    }
}
