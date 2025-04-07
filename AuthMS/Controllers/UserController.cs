using Application.Dtos.Request;
using Application.Dtos.Response;
using Application.Exceptions;
using Application.Interfaces.IServices.IUserServices;
using FluentValidation;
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
        private readonly IUserPutServices _userPutService;

        public UserController(IUserPostServices userPostService, IUserPutServices userPutService)
        {
            _userPostService = userPostService;
            _userPutService = userPutService;
        }

        /// <summary>
        /// Creates a new user with the provided details.
        /// </summary> 
        /// <param name="request">The details of the user to be created.</param>
        /// <response code="201">Success</response>
        [HttpPost]
        [ProducesResponseType(typeof(UserResponse), 201)]
        [ProducesResponseType(typeof(ApiError), 400)]
        public async Task<IActionResult> RegisterUser(UserRequest request)
        {
            try
            {
                var result = await _userPostService.Register(request);
                return new JsonResult(result) { StatusCode = 201 };
            }
            catch (ValidationException ex)
            {
                return BadRequest(new ApiError { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiError { Message = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing user with the specified details.
        /// </summary>
        /// <param name="Id">The unique identifier of the user to be updated.</param>
        /// <param name="request">The updated details of the user.</param>
        /// <response code="200">Success</response>         
        [HttpPut("{Id}")]
        [ProducesResponseType(typeof(UserResponse), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> UpdateUser(int Id, UserUpdateRequest request)
        {
            try
            {
                var result = await _userPutService.UpdateUser(Id, request);
                return new JsonResult(result) { StatusCode = 200 };
            }
            catch (ValidationException ex)
            {
                return BadRequest(new ApiError { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiError { Message = ex.Message });
            }
        }
    }
}
