using SSDP.Database.Models;
namespace SSDP.Database.Interfaces
{
    public interface IUserRepository
    {
        Task<int> AddUser(User user);
        Task<bool> UpdateUser(User user);
        Task<bool> DeleteUser(int id);
        Task<User> GetUser(int id);
        Task<int> GetUser(string name);


    }
}
