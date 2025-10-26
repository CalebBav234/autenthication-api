using Autenthication.Models;
namespace Autenthication.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetUserByEmail(string email);
        Task AddUser(User user);
        
    }
}