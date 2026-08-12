using LibraryService.Domain.Entities;

namespace LibraryService.Application.Interfaces;

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAsync(int libraryId, int[] ids);

    Task<Book> AddAsync(int libraryId, Book book);

    Task<Book> UpdateAsync(int libraryId, Book book);

    Task<bool> DeleteAsync(int libraryId, Book book);

    Task<bool> LibraryExistsAsync(int libraryId);

    Task<bool> ExistsAsync(int libraryId, int bookId);
}