using AutoMapper;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Service.Common;
using Service.ViewModels.User;

namespace Service.Repository.Users
{
    public class UserService : IUser
    {
        private readonly IMapper _mapper;
        private readonly LMSDbContext _cDbContext;
        public UserService(LMSDbContext dbContext, IMapper mapper)
        {
            this._cDbContext = dbContext;
            this._mapper = mapper;
        }

        public async Task<User> CreateUserAsync(string serialNumber, string email, string password)
        {
            try
            {
                User newUser = new User
                {
                    StartDate = DateTime.UtcNow,
                    EndDate = DateTime.UtcNow.AddYears(1),
                    LastModified = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = false,
                    IsSignup = false,
                    IsDeleted = false,
                    Password = EncryptDecrypt.EncryptString(password),
                    SerialNo = serialNumber,
                    UserEmail = email,
                    RoleId = 1,
                    StatusId = 1,
                    SubscriptionId = 1,
                    ProfileKey = CodeGenerator.GenerateAlphaKey()
                };
                _cDbContext.Users.Add(newUser);
                await _cDbContext.SaveChangesAsync();
                return newUser;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<UserViewModel>> GetUsersAsync(string? profileKey)
        {
            if (string.IsNullOrEmpty(profileKey))
            {
                var users = await _cDbContext.Users
                    .Where(u => !u.IsDeleted)
                    .ToListAsync();

                return _mapper.Map<List<UserViewModel>>(users);
            }
            var user = await _cDbContext.Users
                .Where(u => u.ProfileKey == profileKey && !u.IsDeleted)
                .FirstOrDefaultAsync();

            if (user == null)
                return new List<UserViewModel>();
            var viewModel = _mapper.Map<UserViewModel>(user);
            return new List<UserViewModel> { viewModel };
        }
    }
}
