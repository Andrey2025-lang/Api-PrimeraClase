using LibraryService.Application.Interfaces;
using LibraryService.Domain.Entities;
using LibraryService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryService.Infrastructure.Persistence.Repositories;

public class BookRepository : IBookRepository
{
    private readonly LibraryContext _context;

    public BookRepository(LibraryContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Book>> GetAsync(int libraryId, int[] ids)
    {
        var query = _context.Books.AsQueryable().Where(b => b.LibraryId == libraryId);

        if (ids != null && ids.Any())
            query = query.Where(b => ids.Contains(b.Id));

        return await query.ToListAsync();
    }

    public async Task<Book> AddAsync(int libraryId, Book book)
    {
        book.LibraryId = libraryId;
        await _context.Books.AddAsync(book);
        await _context.SaveChangesAsync();
        return book;
    }

    public async Task<Book> UpdateAsync(int libraryId, Book book)
    {
        var bookForChanges = await _context.Books.SingleAsync(x => x.Id == book.Id && x.LibraryId == libraryId);
        bookForChanges.Name = book.Name;
        bookForChanges.Category = book.Category;

        _context.Books.Update(bookForChanges);
        await _context.SaveChangesAsync();
        return book;
    }

    public async Task<bool> DeleteAsync(int libraryId, Book book)
    {
        var bookForDeletion = await _context.Books.SingleOrDefaultAsync(x => x.Id == book.Id && x.LibraryId == libraryId);
        if (bookForDeletion == null)
            return false;

        _context.Books.Remove(bookForDeletion);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> LibraryExistsAsync(int libraryId)
    {
        return await _context.Libraries.AnyAsync(l => l.Id == libraryId);
    }

    public async Task<bool> ExistsAsync(int libraryId, int bookId)
    {
        return await _context.Books.AnyAsync(b => b.Id == bookId && b.LibraryId == libraryId);
    }
}