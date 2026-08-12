using MediatR;

namespace LibraryService.WebAPI.Features.Libraries.GetLibrary;

public record GetLibraryQuery(int Id) : IRequest<LibraryResponse>;