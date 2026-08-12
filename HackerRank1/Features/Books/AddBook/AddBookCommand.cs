using MediatR;

namespace LibraryService.WebAPI.Features.Books.AddBook;

public record AddBookCommand(int LibraryId, string Name, string? Category) : IRequest<BookResponse>;