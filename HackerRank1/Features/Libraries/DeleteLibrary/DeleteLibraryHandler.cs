using LibraryService.WebAPI.Domain.Exceptions;
using LibraryService.WebAPI.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LibraryService.WebAPI.Features.Libraries.DeleteLibrary;

public class DeleteLibraryHandler : IRequestHandler<DeleteLibraryCommand, Unit>
{
    private readonly LibraryContext _context;

    public DeleteLibraryHandler(LibraryContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(DeleteLibraryCommand request, CancellationToken cancellationToken)
    {
        var library = await _context.Libraries
            .SingleOrDefaultAsync(l => l.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException($"Library with id {request.Id} was not found.");

        _context.Libraries.Remove(library);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}