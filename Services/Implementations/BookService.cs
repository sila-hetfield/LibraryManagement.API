using AutoMapper;
using LibraryManagement.API.DTOs;
using LibraryManagement.API.Entities;
using LibraryManagement.API.Repositories.Interfaces;
using LibraryManagement.API.Services.Interfaces;

namespace LibraryManagement.API.Services.Implementations
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IMapper _mapper;

        public BookService(IBookRepository bookRepository, IMapper mapper)
        {
            _bookRepository = bookRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BookDto>> GetAllAsync()
        {
            var books = await _bookRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<BookDto>>(books);
        }

        public async Task<BookDto?> GetByIdAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            return book is null ? null : _mapper.Map<BookDto>(book);
        }

        public async Task<IEnumerable<BookDto>> GetByCategoryIdAsync(int categoryId)
        {
            // Repository interface'i degistirmeden, mevcut GetAllAsync uzerinden filtreliyoruz.
            var books = await _bookRepository.GetAllAsync();
            var filtered = books.Where(b => b.CategoryId == categoryId);
            return _mapper.Map<IEnumerable<BookDto>>(filtered);
        }

        public async Task<BookDto> CreateAsync(CreateBookDto dto)
        {
            var book = _mapper.Map<Book>(dto);

            await _bookRepository.AddAsync(book);
            await _bookRepository.SaveChangesAsync();

            // Author/Category navigation'lari (isimleri) doldurmak icin kaydi Include'li tekrar cekiyoruz.
            var created = await _bookRepository.GetByIdAsync(book.Id);
            return _mapper.Map<BookDto>(created);
        }

        public async Task<bool> UpdateAsync(int id, UpdateBookDto dto)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book is null)
            {
                return false;
            }

            _mapper.Map(dto, book);
            _bookRepository.Update(book);
            await _bookRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book is null)
            {
                return false;
            }

            _bookRepository.Delete(book);
            await _bookRepository.SaveChangesAsync();

            return true;
        }
    }
}
