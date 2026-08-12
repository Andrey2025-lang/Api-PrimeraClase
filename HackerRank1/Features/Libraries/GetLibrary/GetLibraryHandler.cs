using LibraryService.WebAPI.Domain.Exceptions;
using LibraryService.WebAPI.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LibraryService.WebAPI.Features.Libraries.GetLibrary;

public class GetLibraryHandler : IRequestHandler<GetLibraryQuery, LibraryResponse>
{
    private readonly LibraryContext _context;

    public GetLibraryHandler(LibraryContext context)
    {
        _context = context;
    }

    public async Task<LibraryResponse> Handle(GetLibraryQuery request, CancellationToken cancellationToken)
    {
        var library = await _context.Libraries
            .AsNoTracking()
            .Where(l => l.Id == request.Id)
            .Select(l => new LibraryResponse(l.Id, l.Name, l.Location))
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"Library with id {request.Id} was not found.");

        return library;
    }
}