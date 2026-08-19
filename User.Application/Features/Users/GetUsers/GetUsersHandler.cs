using User.Application.DTOs;
using User.Domain.Interfaces;

namespace User.Application.Features.Users.GetUsers
{
    public class GetUsersHandler
    {
        private readonly IUserRepository _userRepository;

        public GetUsersHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<UserDto>> Handle(
            GetUsersQuery query)
        {
            var users = await _userRepository.GetAll(query.Role);

            return users.Select(user =>
                new UserDto(
                    user.Id,
                    user.Email,
                    user.Role.ToString()));
        }
    }
}