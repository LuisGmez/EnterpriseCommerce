using User.Application.Exceptions;
using User.Application.Interfaces;
using User.Domain.Interfaces;

namespace User.Application.Features.Users.LoginUser
{
    public class LoginUserHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public LoginUserHandler(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<LoginResult> Handle(
            LoginUserCommand command)
        {
            var email = command.Email
                .Trim()
                .ToLowerInvariant();

            var user =
                await _userRepository.GetByEmail(email);

            if (user is null)
            {
                throw new UnauthorizedException(
                    "Invalid email or password.");
            }

            var passwordIsValid =
                _passwordHasher.Verify(
                    command.Password,
                    user.PasswordHash);

            if (!passwordIsValid)
            {
                throw new UnauthorizedException(
                    "Invalid email or password.");
            }

            var token = _jwtTokenGenerator.GenerateToken(
                user.Id,
                user.Email,
                user.Role);

            return new LoginResult(
                user.Id,
                user.Email,
                user.Role.ToString(),
                token);
        }
    }
}