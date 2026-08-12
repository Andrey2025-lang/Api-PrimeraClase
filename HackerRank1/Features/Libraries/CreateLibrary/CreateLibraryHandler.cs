using LibraryService.WebAPI.Domain.Entities;
using LibraryService.WebAPI.Infrastructure;
using MediatR;

namespace LibraryService.WebAPI.Features.Libraries.CreateLibrary;

public class CreateLibraryHandler : IRequestHandler<CreateLibraryCommand, LibraryResponse>
{
    private readonly LibraryContext _context;

    public CreateLibraryHandler(LibraryContext context)
    {
        _context = context;
    }

    public async Task<LibraryResponse> Handle(CreateLibraryCommand request, CancellationToken cancellationToken)
    {
        var library = new Library
        {
            Name = request.Name,
            Location = request.Location
        };

        _context.Libraries.Add(library);
        await _context.SaveChangesAsync(cancellationToken);

        return new LibraryResponse(library.Id, library.Name, library.Location);
    }
}