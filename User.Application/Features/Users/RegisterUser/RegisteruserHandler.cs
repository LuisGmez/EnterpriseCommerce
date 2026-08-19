using FluentValidation;
using User.Application.Exceptions;
using User.Application.Interfaces;
using User.Domain.Entities;
using User.Domain.Enums;
using User.Domain.Interfaces;

namespace User.Application.Features.Users.RegisterUser
{
    public class RegisterUserHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IValidator<RegisterUserCommand> _validator;

        public RegisterUserHandler(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IValidator<RegisterUserCommand> validator)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _validator = validator;
        }

        public async Task<Guid> Handle(
            RegisterUserCommand command)
        {

            await _validator.ValidateAndThrowAsync(command);

            var email = command.Email
                .Trim()
                .ToLowerInvariant();

            var emailExists =
                await _userRepository.ExistsByEmail(email);

            if (emailExists)
            {
                throw new ConflictException(
                    "A user with this email already exists.");
            }

            var passwordHash =
                _passwordHasher.Hash(command.Password);

            var user = new UserEntity(
                email,
                passwordHash,
                UserRole.User);

            await _userRepository.Add(user);

            return user.Id;
        }
    }
}