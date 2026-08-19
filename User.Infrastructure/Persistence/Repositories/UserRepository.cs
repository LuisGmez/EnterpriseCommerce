using Microsoft.EntityFrameworkCore;
using User.Domain.Entities;
using User.Domain.Enums;
using User.Domain.Interfaces;

namespace User.Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly UserDbContext _context;

        public UserRepository(UserDbContext context)
        {
            _context = context;
        }

        public async Task<UserEntity?> GetById(Guid id)
        {
            return await _context.Users
                .FirstOrDefaultAsync(user => user.Id == id);
        }

        public async Task<UserEntity?> GetByEmail(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(user => user.Email == email);
        }

        public async Task<List<UserEntity>> GetAll(UserRole? role = null)
        {
            var query = _context.Users.AsQueryable();

            if (role.HasValue)
            {
                query = query.Where(user => user.Role == role.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<bool> ExistsByEmail(string email)
        {
            return await _context.Users
                .AnyAsync(user => user.Email == email);
        }

        public async Task Add(UserEntity user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task Update(UserEntity user)
        {
            _context.Users.Update(user);

            await _context.SaveChangesAsync();
        }

        public async Task Delete(UserEntity user)
        {
            _context.Users.Remove(user);

            await _context.SaveChangesAsync();
        }
    }
}