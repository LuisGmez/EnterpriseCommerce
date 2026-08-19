using User.Application.Exceptions;
using User.Domain.Enums;
using User.Domain.Interfaces;

namespace User.Application.Features.Users.PromoteUser
{
    public class PromoteUserHandler
    {
        private readonly IUserRepository _userRepository;

        public PromoteUserHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task Handle(PromoteUserCommand command)
        {
            var user = await _userRepository.GetById(command.UserId);

            if (user is null)
            {
                throw new NotFoundException("User not found.");
            }

            user.ChangeRole(UserRole.Admin);

            await _userRepository.Update(user);
        }
    }
}