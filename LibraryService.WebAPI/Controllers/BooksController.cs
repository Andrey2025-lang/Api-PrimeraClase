using System.Threading.Tasks;
using LibraryService.Application.DTO;
using LibraryService.Application.Exceptions;
using LibraryService.Application.Interfaces;
using LibraryService.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.WebAPI.Controllers;

[ApiController]
[Route("api/libraries/{libraryId}/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBooksService _booksService;

    public BooksController(IBooksService booksService)
    {
        _booksService = booksService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int libraryId)
    {
        try
        {
            var books = await _booksService.Get(libraryId, null);
            return Ok(books);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<IActionResult> Add(int libraryId, [FromBody] BookForm bookForm)
    {
        var book = new Book
        {
            Name = bookForm.Name,
            Category = bookForm.Category
        };

        try
        {
            var addedBook = await _booksService.Add(libraryId, book);
            return Created($"/api/libraries/{libraryId}/books/{addedBook.Id}", addedBook);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }
}