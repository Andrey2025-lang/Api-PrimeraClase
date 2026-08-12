using MediatR;

namespace LibraryService.WebAPI.Features.Books.GetBooks;

public record GetBooksQuery(int LibraryId) : IRequest<IReadOnlyList<BookResponse>>;