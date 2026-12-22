using Entities;

namespace Repository
{
    public interface IUserRepository
    {
        //The assignment asks all functions to use async/await: return Task<User>
        User AddUser(User user);
        Task<User> GetUserById(int id);
        Task<User> Login(User user);
        Task<User> UpdateUser(User userToUpdate);
    }
}