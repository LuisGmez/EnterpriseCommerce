using User.Application.Exceptions;
using User.Domain.Enums;
using User.Domain.Interfaces;

namespace User.Application.Features.Users.DeleteUser
{
    public class DeleteUserHandler
    {
        private readonly IUserRepository _userRepository;

        public DeleteUserHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task Handle(DeleteUserCommand command)
        {
            if (command.Id == command.CurrentUserId)
            {
                throw new ConflictException(
                    "You cannot delete your own account.");
            }

            var user = await _userRepository.GetById(command.Id);

            if (user is null)
            {
                throw new NotFoundException("User not found.");
            }

            await _userRepository.Delete(user);
        }
    }
}