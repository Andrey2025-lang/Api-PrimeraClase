using LibraryService.WebAPI.Domain.Exceptions;
using LibraryService.WebAPI.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LibraryService.WebAPI.Features.Books.GetBooks;

public class GetBooksHandler : IRequestHandler<GetBooksQuery, IReadOnlyList<BookResponse>>
{
    private readonly LibraryContext _context;

    public GetBooksHandler(LibraryContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<BookResponse>> Handle(GetBooksQuery request, CancellationToken cancellationToken)
    {
        var libraryExists = await _context.Libraries
            .AnyAsync(l => l.Id == request.LibraryId, cancellationToken);

        if (!libraryExists)
        {
            throw new NotFoundException($"Library with id {request.LibraryId} was not found.");
        }

        return await _context.Books
            .AsNoTracking()
            .Where(b => b.LibraryId == request.LibraryId)
            .OrderBy(b => b.Id)
            .Select(b => new BookResponse(b.Id, b.Name, b.Category, b.LibraryId))
            .ToListAsync(cancellationToken);
    }
}