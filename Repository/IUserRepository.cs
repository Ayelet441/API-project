using Entities;

namespace Repository
{
    public interface IUserRepository
    {
        User AddUser(User user);
        Task<User> GetUserById(int id);
        Task<User> Login(User user);
        Task<User> UpdateUser(User userToUpdate);
    }
}