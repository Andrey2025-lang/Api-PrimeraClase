namespace LibraryService.WebAPI.Features.Books;

public record BookResponse(int Id, string Name, string Category, int LibraryId);