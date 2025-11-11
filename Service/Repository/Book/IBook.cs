namespace Service.Repository.Book
{
    public interface IBook
    {
        Task<List<DataAccessLayer.Models.Book>> GetAllAsync();
        Task<DataAccessLayer.Models.Book?> GetByIdAsync(int id);
        Task<DataAccessLayer.Models.Book> CreateAsync(DataAccessLayer.Models.Book book);
        Task<DataAccessLayer.Models.Book> UpdateAsync(DataAccessLayer.Models.Book book);
        Task<bool> DeleteAsync(int id);
        Task<List<DataAccessLayer.Models.Book>> GetByAuthorIdAsync(int authorId);
        Task<List<DataAccessLayer.Models.Book>> GetByPublisherIdAsync(int publisherId);
    }
}

