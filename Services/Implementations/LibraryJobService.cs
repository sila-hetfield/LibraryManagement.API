using LibraryManagement.API.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Services.Implementations
{
    public class LibraryJobService
    {
        private readonly LibraryDbContext _context;

        public LibraryJobService(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task StokKontrolu()
        {
            var azStoklular = await _context.Books
                .Where(b => b.Stock < 5)
                .ToListAsync();

            if (azStoklular.Any())
            {
                foreach (var book in azStoklular)
                {
                    Console.WriteLine($"[HANGFIRE] Stok azaldı: {book.Title} - Kalan: {book.Stock}");
                }
            }
            else
            {
                Console.WriteLine($"[HANGFIRE] Tüm kitapların stoğu yeterli. Kontrol zamanı: {DateTime.Now}");
            }
        }
    }
}