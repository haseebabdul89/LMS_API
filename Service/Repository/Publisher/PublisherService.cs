using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using PublisherModel = DataAccessLayer.Models.Publisher;

namespace Service.Repository.Publisher
{
    public class PublisherService : IPublisher
    {
        private readonly LMSDbContext _dbContext;

        public PublisherService(LMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<PublisherModel>> GetAllAsync()
        {
            return await _dbContext.Publishers.ToListAsync();
        }

        public async Task<PublisherModel?> GetByIdAsync(int id)
        {
            return await _dbContext.Publishers.FindAsync(id);
        }

        public async Task<PublisherModel> CreateAsync(PublisherModel publisher)
        {
            _dbContext.Publishers.Add(publisher);
            await _dbContext.SaveChangesAsync();
            return publisher;
        }

        public async Task<PublisherModel> UpdateAsync(PublisherModel publisher)
        {
            _dbContext.Publishers.Update(publisher);
            await _dbContext.SaveChangesAsync();
            return publisher;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var publisher = await _dbContext.Publishers.FindAsync(id);
            if (publisher == null)
                return false;

            _dbContext.Publishers.Remove(publisher);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}

