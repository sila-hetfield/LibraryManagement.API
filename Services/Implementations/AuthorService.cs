using AutoMapper;
using LibraryManagement.API.DTOs;
using LibraryManagement.API.Entities;
using LibraryManagement.API.Repositories.Interfaces;
using LibraryManagement.API.Services.Interfaces;

namespace LibraryManagement.API.Services.Implementations
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository;
        private readonly IMapper _mapper;

        public AuthorService(IAuthorRepository authorRepository, IMapper mapper)
        {
            _authorRepository = authorRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AuthorDto>> GetAllAsync()
        {
            var authors = await _authorRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<AuthorDto>>(authors);
        }

        public async Task<AuthorDto?> GetByIdAsync(int id)
        {
            var author = await _authorRepository.GetByIdAsync(id);
            return author is null ? null : _mapper.Map<AuthorDto>(author);
        }

        public async Task<AuthorDto> CreateAsync(CreateAuthorDto dto)
        {
            var author = _mapper.Map<Author>(dto);

            await _authorRepository.AddAsync(author);
            await _authorRepository.SaveChangesAsync();

            return _mapper.Map<AuthorDto>(author);
        }

        public async Task<bool> UpdateAsync(int id, UpdateAuthorDto dto)
        {
            var author = await _authorRepository.GetByIdAsync(id);
            if (author is null)
            {
                return false;
            }

            _mapper.Map(dto, author);
            _authorRepository.Update(author);
            await _authorRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var author = await _authorRepository.GetByIdAsync(id);
            if (author is null)
            {
                return false;
            }

            _authorRepository.Delete(author);
            await _authorRepository.SaveChangesAsync();

            return true;
        }
    }
}
