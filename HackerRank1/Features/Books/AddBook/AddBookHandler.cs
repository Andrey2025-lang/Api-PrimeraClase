using LibraryService.WebAPI.Domain.Entities;
using LibraryService.WebAPI.Domain.Exceptions;
using LibraryService.WebAPI.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LibraryService.WebAPI.Features.Books.AddBook;

public class AddBookHandler : IRequestHandler<AddBookCommand, BookResponse>
{
    private readonly LibraryContext _context;

    public AddBookHandler(LibraryContext context)
    {
        _context = context;
    }

    public async Task<BookResponse> Handle(AddBookCommand request, CancellationToken cancellationToken)
    {
        var libraryExists = await _context.Libraries
            .AnyAsync(l => l.Id == request.LibraryId, cancellationToken);

        if (!libraryExists)
        {
            throw new NotFoundException($"Library with id {request.LibraryId} was not found.");
        }

        var book = new Book
        {
            LibraryId = request.LibraryId,
            Name = request.Name,
            Category = string.IsNullOrWhiteSpace(request.Category) ? "General" : request.Category
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync(cancellationToken);

        return new BookResponse(book.Id, book.Name, book.Category, book.LibraryId);
    }
}