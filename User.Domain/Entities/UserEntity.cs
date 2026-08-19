using User.Domain.Enums;
using User.Domain.Exceptions;

namespace User.Domain.Entities
{
    public class UserEntity
    {
        public Guid Id { get; private set; }

        public string Email { get; private set; }

        public string PasswordHash { get; private set; }

        public UserRole Role { get; private set; }

        private UserEntity()
        {
            Email = string.Empty;
            PasswordHash = string.Empty;
        }

        public UserEntity(
            string email,
            string passwordHash,
            UserRole role)
        {
            Validate(email, passwordHash);

            Id = Guid.NewGuid();
            Email = email;
            PasswordHash = passwordHash;
            Role = role;
        }

        public void ChangeRole(UserRole role)
        {
            Role = role;
        }

        private static void Validate(
            string email,
            string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new DomainException(
                    "User email is required.");
            }

            if (string.IsNullOrWhiteSpace(passwordHash))
            {
                throw new DomainException(
                    "Password hash is required.");
            }
        }
    }
}
