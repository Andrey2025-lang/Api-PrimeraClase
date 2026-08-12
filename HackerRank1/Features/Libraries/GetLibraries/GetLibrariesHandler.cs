using LibraryService.WebAPI.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LibraryService.WebAPI.Features.Libraries.GetLibraries;

public class GetLibrariesHandler : IRequestHandler<GetLibrariesQuery, IReadOnlyList<LibraryResponse>>
{
    private readonly LibraryContext _context;

    public GetLibrariesHandler(LibraryContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<LibraryResponse>> Handle(
        GetLibrariesQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.Libraries
            .AsNoTracking()
            .OrderBy(l => l.Id)
            .Select(l => new LibraryResponse(l.Id, l.Name, l.Location))
            .ToListAsync(cancellationToken);
    }
}