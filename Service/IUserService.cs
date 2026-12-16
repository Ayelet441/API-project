using Entities;

namespace Service
{
    public interface IUserService
    {
        User AddUser(User User);
        Task<User> GetUserById(int id);
        Task<User> Login(User user);
        Task<User> UpdateUser(User userToUpdate);
    }
}