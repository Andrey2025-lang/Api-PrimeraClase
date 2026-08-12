using LibraryService.WebAPI.Features.Books.AddBook;
using LibraryService.WebAPI.Features.Books.GetBooks;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.WebAPI.Controllers;

[ApiController]
[Route("api/libraries/{libraryId}/books")]
public class BooksController : ControllerBase
{
    private readonly IMediator _mediator;

    public BooksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int libraryId)
    {
        var books = await _mediator.Send(new GetBooksQuery(libraryId));
        return Ok(books);
    }

    [HttpPost]
    public async Task<IActionResult> Add(int libraryId, AddBookCommand command)
    {
        var book = await _mediator.Send(command with { LibraryId = libraryId });
        return Created($"/api/libraries/{book.LibraryId}/books/{book.Id}", book);
    }
}