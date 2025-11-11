using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using BookEditionModel = DataAccessLayer.Models.BookEdition;

namespace Service.Repository.BookEdition
{
    public class BookEditionService : IBookEdition
    {
        private readonly LMSDbContext _dbContext;

        public BookEditionService(LMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<BookEditionModel>> GetAllAsync()
        {
            return await _dbContext.BookEditions
                .Include(be => be.Book)
                .ToListAsync();
        }

        public async Task<BookEditionModel?> GetByIdAsync(int id)
        {
            return await _dbContext.BookEditions
                .Include(be => be.Book)
                .FirstOrDefaultAsync(be => be.EditionId == id);
        }

        public async Task<BookEditionModel> CreateAsync(BookEditionModel bookEdition)
        {
            _dbContext.BookEditions.Add(bookEdition);
            await _dbContext.SaveChangesAsync();
            return bookEdition;
        }

        public async Task<BookEditionModel> UpdateAsync(BookEditionModel bookEdition)
        {
            _dbContext.BookEditions.Update(bookEdition);
            await _dbContext.SaveChangesAsync();
            return bookEdition;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var bookEdition = await _dbContext.BookEditions.FindAsync(id);
            if (bookEdition == null)
                return false;

            _dbContext.BookEditions.Remove(bookEdition);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<BookEditionModel>> GetByBookIdAsync(int bookId)
        {
            return await _dbContext.BookEditions
                .Where(be => be.BookId == bookId)
                .Include(be => be.Book)
                .ToListAsync();
        }
    }
}

