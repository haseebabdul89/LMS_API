namespace Service.Repository.BookEdition
{
    public interface IBookEdition
    {
        Task<List<DataAccessLayer.Models.BookEdition>> GetAllAsync();
        Task<DataAccessLayer.Models.BookEdition?> GetByIdAsync(int id);
        Task<DataAccessLayer.Models.BookEdition> CreateAsync(DataAccessLayer.Models.BookEdition bookEdition);
        Task<DataAccessLayer.Models.BookEdition> UpdateAsync(DataAccessLayer.Models.BookEdition bookEdition);
        Task<bool> DeleteAsync(int id);
        Task<List<DataAccessLayer.Models.BookEdition>> GetByBookIdAsync(int bookId);
    }
}

