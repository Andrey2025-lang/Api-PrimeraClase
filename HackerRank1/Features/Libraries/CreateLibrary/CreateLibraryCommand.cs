using MediatR;

namespace LibraryService.WebAPI.Features.Libraries.CreateLibrary;

public record CreateLibraryCommand(string Name, string Location) : IRequest<LibraryResponse>;