namespace Service.Repository.Profile
{
    public interface IProfile
    {
        Task<List<DataAccessLayer.Models.Profile>> GetAllAsync();
        Task<DataAccessLayer.Models.Profile?> GetByIdAsync(int id);
        Task<DataAccessLayer.Models.Profile> CreateAsync(DataAccessLayer.Models.Profile profile);
        Task<DataAccessLayer.Models.Profile> UpdateAsync(DataAccessLayer.Models.Profile profile);
        Task<bool> DeleteAsync(int id);
        Task<List<DataAccessLayer.Models.Profile>> GetByUserIdAsync(int userId);
    }
}

