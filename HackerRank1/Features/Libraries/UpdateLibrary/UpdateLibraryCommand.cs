using MediatR;

namespace LibraryService.WebAPI.Features.Libraries.UpdateLibrary;

public record UpdateLibraryCommand(int Id, string Name, string Location) : IRequest<Unit>;