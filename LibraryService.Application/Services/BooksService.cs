using LibraryService.Application.Exceptions;
using LibraryService.Application.Interfaces;
using LibraryService.Domain.Entities;

namespace LibraryService.Application.Services;

public class BooksService : IBooksService
{
    private readonly IBookRepository _bookRepository;

    public BooksService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<IEnumerable<Book>> Get(int libraryId, int[] ids)
    {
        if (!await _bookRepository.LibraryExistsAsync(libraryId))
            throw new NotFoundException($"Library with id {libraryId} was not found.");

        return await _bookRepository.GetAsync(libraryId, ids);
    }

    public async Task<Book> Add(int libraryId, Book book)
    {
        if (!await _bookRepository.LibraryExistsAsync(libraryId))
            throw new NotFoundException($"Library with id {libraryId} was not found.");

        return await _bookRepository.AddAsync(libraryId, book);
    }

    public async Task<Book> Update(int libraryId, Book book)
    {
        if (!await _bookRepository.LibraryExistsAsync(libraryId))
            throw new NotFoundException($"Library with id {libraryId} was not found.");

        if (!await _bookRepository.ExistsAsync(libraryId, book.Id))
            throw new NotFoundException($"Book with id {book.Id} was not found in library {libraryId}.");

        return await _bookRepository.UpdateAsync(libraryId, book);
    }

    public async Task<bool> Delete(int libraryId, Book book)
    {
        if (!await _bookRepository.LibraryExistsAsync(libraryId))
            throw new NotFoundException($"Library with id {libraryId} was not found.");

        if (!await _bookRepository.ExistsAsync(libraryId, book.Id))
            throw new NotFoundException($"Book with id {book.Id} was not found in library {libraryId}.");

        return await _bookRepository.DeleteAsync(libraryId, book);
    }
}