using MediatR;

namespace LibraryService.WebAPI.Features.Libraries.DeleteLibrary;

public record DeleteLibraryCommand(int Id) : IRequest<Unit>;