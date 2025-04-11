using Application.Dtos.Request;
using Application.Dtos.Response;
using Application.Exceptions;
using Application.Interfaces.ICommand;
using Application.Interfaces.IQuery;
using Application.Interfaces.IServices.IAuthServices;
using Application.Interfaces.IServices.ICryptographyService;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCase.AuthServices
{
    public class PasswordResetService : IPasswordResetService
    {
        private readonly IUserQuery _userQuery;
        private readonly IUserCommand _userCommand;
        private readonly ICryptographyService _cryptographyService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PasswordResetService(IUserQuery userQuery, IUserCommand userCommand, ICryptographyService cryptographyService, IHttpContextAccessor httpContextAccessor)
        {
            _userQuery = userQuery;
            _userCommand = userCommand;
            _cryptographyService = cryptographyService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<GenericResponse> ChangePassword(PasswordChangeRequest request)
        {
            var httpContext = _httpContextAccessor.HttpContext;

            //Valido que se tenga la ID del usuario en el claim
            var userIdString = httpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userIdString == null || !int.TryParse(userIdString, out var userId))
            {
                throw new InvalidValueException("El usuario no está autenticado o el ID de usuario es inválido.");
            }

            var user = await _userQuery.GetUserById(userId);

            if (user == null)
            {
                throw new InvalidValueException("No se encontró el usuario.");
            }

            bool isPasswordValid = await _cryptographyService.VerifyPassword(user.Password, request.CurrentPassword);

            if (!isPasswordValid)
            {
                throw new BadRequestException("La contraseña actual es incorrecta.");
            }

            user.Password = await _cryptographyService.HashPassword(request.NewPassword);

            await _userCommand.Update(user);

            return new GenericResponse { Message = "¡Tu contraseña ha sido cambiada exitosamente!" };
        }
    }
}
