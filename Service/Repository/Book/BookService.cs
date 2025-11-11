using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using BookModel = DataAccessLayer.Models.Book;

namespace Service.Repository.Book
{
    public class BookService : IBook
    {
        private readonly LMSDbContext _dbContext;

        public BookService(LMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<BookModel>> GetAllAsync()
        {
            return await _dbContext.Books
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookEdition)
                .ToListAsync();
        }

        public async Task<BookModel?> GetByIdAsync(int id)
        {
            return await _dbContext.Books
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookEdition)
                .FirstOrDefaultAsync(b => b.BookId == id);
        }

        public async Task<BookModel> CreateAsync(BookModel book)
        {
            _dbContext.Books.Add(book);
            await _dbContext.SaveChangesAsync();
            return book;
        }

        public async Task<BookModel> UpdateAsync(BookModel book)
        {
            _dbContext.Books.Update(book);
            await _dbContext.SaveChangesAsync();
            return book;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var book = await _dbContext.Books.FindAsync(id);
            if (book == null)
                return false;

            _dbContext.Books.Remove(book);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<BookModel>> GetByAuthorIdAsync(int authorId)
        {
            return await _dbContext.Books
                .Where(b => b.AuthorId == authorId)
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .ToListAsync();
        }

        public async Task<List<BookModel>> GetByPublisherIdAsync(int publisherId)
        {
            return await _dbContext.Books
                .Where(b => b.PublisherId == publisherId)
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .ToListAsync();
        }
    }
}

