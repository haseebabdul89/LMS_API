using DataAccessLayer.Models;
using Service.ViewModels.User;

namespace Service.Repository.Users
{
    public interface IUser
    {
        public Task<List<UserViewModel>> GetUsersAsync(string? profileKey = "");
        public Task<User> CreateUserAsync(string serialNumber, string email, string password);
    }
}
