using LibraryService.Domain.Entities;

namespace LibraryService.Application.Interfaces;

public interface IBooksService
{
    Task<IEnumerable<Book>> Get(int libraryId, int[] ids);

    Task<Book> Add(int libraryId, Book book);

    Task<Book> Update(int libraryId, Book book);

    Task<bool> Delete(int libraryId, Book book);
}