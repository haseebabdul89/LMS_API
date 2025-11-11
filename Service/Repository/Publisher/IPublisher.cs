namespace Service.Repository.Publisher
{
    public interface IPublisher
    {
        Task<List<DataAccessLayer.Models.Publisher>> GetAllAsync();
        Task<DataAccessLayer.Models.Publisher?> GetByIdAsync(int id);
        Task<DataAccessLayer.Models.Publisher> CreateAsync(DataAccessLayer.Models.Publisher publisher);
        Task<DataAccessLayer.Models.Publisher> UpdateAsync(DataAccessLayer.Models.Publisher publisher);
        Task<bool> DeleteAsync(int id);
    }
}

