using Microsoft.EntityFrameworkCore;
using User.Application.Interfaces;
using User.Domain.Entities;
using User.Domain.Enums;

namespace User.Infrastructure.Persistence.Seed
{
    public class UserDbSeeder
    {
        private readonly UserDbContext _context;
        private readonly IPasswordHasher _passwordHasher;

        public UserDbSeeder(
            UserDbContext context,
            IPasswordHasher passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task SeedAdminAsync(
            string email,
            string password)
        {
            email = email
                .Trim()
                .ToLowerInvariant();

            var adminExists = await _context.Users
                .AnyAsync(user => user.Email == email);

            if (adminExists)
            {
                return;
            }

            var passwordHash =
                _passwordHasher.Hash(password);

            var admin = new UserEntity(
                email,
                passwordHash,
                UserRole.Admin);

            await _context.Users.AddAsync(admin);

            await _context.SaveChangesAsync();
        }
    }
}