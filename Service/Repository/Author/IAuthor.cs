using Service.ViewModels.Author;

namespace Service.Repository.Author
{
    public interface IAuthor
    {
        Task<List<AuthorRequestDto>> GetAllAsync();
        Task<AuthorRequestDto?> GetByIdAsync(int id);
        Task<AuthorRequestDto> CreateAsync(AuthorRequestDto author);
        Task<AuthorRequestDto> UpdateAsync(AuthorRequestDto author);
        Task<bool> DeleteAsync(int id);
    }
}

