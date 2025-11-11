using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using BookAssignmentModel = DataAccessLayer.Models.BookAssignment;

namespace Service.Repository.BookAssignment
{
    public class BookAssignmentService : IBookAssignment
    {
        private readonly LMSDbContext _dbContext;

        public BookAssignmentService(LMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<BookAssignmentModel>> GetAllAsync()
        {
            return await _dbContext.BookAssignments
                .Include(ba => ba.User)
                .Include(ba => ba.Book)
                .ToListAsync();
        }

        public async Task<BookAssignmentModel?> GetByIdAsync(long id)
        {
            return await _dbContext.BookAssignments
                .Include(ba => ba.User)
                .Include(ba => ba.Book)
                .FirstOrDefaultAsync(ba => ba.Id == id);
        }

        public async Task<BookAssignmentModel> CreateAsync(BookAssignmentModel bookAssignment)
        {
            _dbContext.BookAssignments.Add(bookAssignment);
            await _dbContext.SaveChangesAsync();
            return bookAssignment;
        }

        public async Task<BookAssignmentModel> UpdateAsync(BookAssignmentModel bookAssignment)
        {
            _dbContext.BookAssignments.Update(bookAssignment);
            await _dbContext.SaveChangesAsync();
            return bookAssignment;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var bookAssignment = await _dbContext.BookAssignments.FindAsync(id);
            if (bookAssignment == null)
                return false;

            _dbContext.BookAssignments.Remove(bookAssignment);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<BookAssignmentModel>> GetByUserIdAsync(int userId)
        {
            return await _dbContext.BookAssignments
                .Where(ba => ba.UserId == userId)
                .Include(ba => ba.User)
                .Include(ba => ba.Book)
                .ToListAsync();
        }

        public async Task<List<BookAssignmentModel>> GetByBookIdAsync(int bookId)
        {
            return await _dbContext.BookAssignments
                .Where(ba => ba.BookId == bookId)
                .Include(ba => ba.User)
                .Include(ba => ba.Book)
                .ToListAsync();
        }
    }
}

