using User.Application.DTOs;
using User.Application.Exceptions;
using User.Domain.Interfaces;

namespace User.Application.Features.Users.GetUserById
{
    public class GetUserByIdHandler
    {
        private readonly IUserRepository _userRepository;

        public GetUserByIdHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserDto> Handle(GetUserByIdQuery query)
        {
            var user = await _userRepository.GetById(query.Id);

            if (user is null)
            {
                throw new NotFoundException("User not found.");
            }

            return new UserDto(
                user.Id,
                user.Email,
                user.Role.ToString());
        }
    }
}