using LibraryService.WebAPI.Domain.Exceptions;
using LibraryService.WebAPI.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LibraryService.WebAPI.Features.Libraries.UpdateLibrary;

public class UpdateLibraryHandler : IRequestHandler<UpdateLibraryCommand, Unit>
{
    private readonly LibraryContext _context;

    public UpdateLibraryHandler(LibraryContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateLibraryCommand request, CancellationToken cancellationToken)
    {
        var library = await _context.Libraries
            .SingleOrDefaultAsync(l => l.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException($"Library with id {request.Id} was not found.");

        library.Name = request.Name;
        library.Location = request.Location;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}