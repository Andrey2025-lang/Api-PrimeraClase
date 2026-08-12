using MediatR;

namespace LibraryService.WebAPI.Features.Libraries.GetLibraries;

public record GetLibrariesQuery : IRequest<IReadOnlyList<LibraryResponse>>;