using LibraryManagement.API.Entities;

namespace LibraryManagement.API.Repositories.Interfaces
{
    public interface IAuthorRepository
    {
        Task<IEnumerable<Author>> GetAllAsync();
        Task<Author?> GetByIdAsync(int id);
        Task AddAsync(Author author);
        void Update(Author author);
        void Delete(Author author);
        Task SaveChangesAsync();
    }
}