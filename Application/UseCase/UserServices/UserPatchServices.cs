using Application.Dtos.Response;
using Application.Exceptions;
using Application.Interfaces.ICommand;
using Application.Interfaces.IQuery;
using Application.Interfaces.IServices.IUserServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCase.UserServices
{
    public class UserPatchServices : IUserPatchServices
    {
        private readonly IUserQuery _userQuery;
        private readonly IUserCommand _userCommand;

        public UserPatchServices(IUserQuery userQuery, IUserCommand userCommand)
        {
            _userQuery = userQuery;
            _userCommand = userCommand;
        }

        public async Task<UserResponse> RemoveUserImage(int Id)
        {
            var user = await _userQuery.GetUserById(Id);

            if (user == null)
            {
                throw new NotFoundException("No se encontró ningún usuario con el ID " + Id);
            }

            user.ImageUrl = "https://icons.veryicon.com/png/o/internet--web/prejudice/user-128.png";

            await _userCommand.Update(user);

            return new UserResponse
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Dni = user.Dni,
                ImageUrl = user.ImageUrl,
                Role = user.Role
            };
        }
    }
}
