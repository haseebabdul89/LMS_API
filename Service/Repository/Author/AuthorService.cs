using AutoMapper;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Service.ViewModels.Author;

namespace Service.Repository.Author
{
    public class AuthorService : IAuthor
    {
        private readonly LMSDbContext _dbContext;
        private readonly IMapper _mapper;

        public AuthorService(LMSDbContext dbContext,IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<List<AuthorRequestDto>> GetAllAsync()
        {
            List<AuthorRequestDto> authors = new();
            var records=await _dbContext.Authors.ToListAsync();
            if(records.Any())
                authors = _mapper.Map<List<AuthorRequestDto>>(records);
            return authors;
        }

        public async Task<AuthorRequestDto?> GetByIdAsync(int id)
        {
            AuthorRequestDto author = new();
            var existingAuthor = await _dbContext.Authors.FirstOrDefaultAsync(a => a.AuthorId == id);
            if(existingAuthor!=null) author=_mapper.Map<AuthorRequestDto>(existingAuthor);
            return author;
        }

        public async Task<AuthorRequestDto> CreateAsync(AuthorRequestDto author)
        {
            var rec = _mapper.Map<DataAccessLayer.Models.Author>(author);
            _dbContext.Authors.Add(rec);
            await _dbContext.SaveChangesAsync();
            var result = _mapper.Map<AuthorRequestDto>(rec);
            return result;
        }

        public async Task<AuthorRequestDto> UpdateAsync(AuthorRequestDto author)
        {
            var existingAuthor = await _dbContext.Authors.FirstOrDefaultAsync(a => a.AuthorId == author.AuthorId);
            if (existingAuthor != null)
            {
                _mapper.Map(author, existingAuthor);
                _dbContext.Authors.Update(existingAuthor);
                await _dbContext.SaveChangesAsync();
            }
            var result = _mapper.Map<AuthorRequestDto>(existingAuthor);
            return result;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existingAuthor = await _dbContext.Authors.FirstOrDefaultAsync(a => a.AuthorId == id).ConfigureAwait(0);
            if (existingAuthor == null)
                return false;

            _dbContext.Authors.Remove(existingAuthor);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}

