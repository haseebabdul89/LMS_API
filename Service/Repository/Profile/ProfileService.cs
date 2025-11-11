using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using ProfileModel = DataAccessLayer.Models.Profile;

namespace Service.Repository.Profile
{
    public class ProfileService : IProfile
    {
        private readonly LMSDbContext _dbContext;

        public ProfileService(LMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<ProfileModel>> GetAllAsync()
        {
            return await _dbContext.Profiles
                .Include(p => p.User)
                .ToListAsync();
        }

        public async Task<ProfileModel?> GetByIdAsync(int id)
        {
            return await _dbContext.Profiles
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<ProfileModel> CreateAsync(ProfileModel profile)
        {
            _dbContext.Profiles.Add(profile);
            await _dbContext.SaveChangesAsync();
            return profile;
        }

        public async Task<ProfileModel> UpdateAsync(ProfileModel profile)
        {
            _dbContext.Profiles.Update(profile);
            await _dbContext.SaveChangesAsync();
            return profile;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var profile = await _dbContext.Profiles.FindAsync(id);
            if (profile == null)
                return false;

            _dbContext.Profiles.Remove(profile);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<ProfileModel>> GetByUserIdAsync(int userId)
        {
            return await _dbContext.Profiles
                .Where(p => p.UserId == userId)
                .Include(p => p.User)
                .ToListAsync();
        }
    }
}

