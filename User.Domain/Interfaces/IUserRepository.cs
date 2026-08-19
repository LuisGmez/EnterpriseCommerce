using User.Domain.Entities;
using User.Domain.Enums;

namespace User.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<UserEntity?> GetById(Guid id);
        Task<UserEntity?> GetByEmail(string email);
        Task<List<UserEntity>> GetAll(UserRole? role = null);
        Task<bool> ExistsByEmail(string email);
        Task Add(UserEntity user);
        Task Update(UserEntity user);
        Task Delete(UserEntity user);
    }
}