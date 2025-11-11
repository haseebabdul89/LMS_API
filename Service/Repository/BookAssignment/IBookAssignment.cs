namespace Service.Repository.BookAssignment
{
    public interface IBookAssignment
    {
        Task<List<DataAccessLayer.Models.BookAssignment>> GetAllAsync();
        Task<DataAccessLayer.Models.BookAssignment?> GetByIdAsync(long id);
        Task<DataAccessLayer.Models.BookAssignment> CreateAsync(DataAccessLayer.Models.BookAssignment bookAssignment);
        Task<DataAccessLayer.Models.BookAssignment> UpdateAsync(DataAccessLayer.Models.BookAssignment bookAssignment);
        Task<bool> DeleteAsync(long id);
        Task<List<DataAccessLayer.Models.BookAssignment>> GetByUserIdAsync(int userId);
        Task<List<DataAccessLayer.Models.BookAssignment>> GetByBookIdAsync(int bookId);
    }
}

