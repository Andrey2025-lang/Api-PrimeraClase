using LibraryService.WebAPI.Features.Libraries.CreateLibrary;
using LibraryService.WebAPI.Features.Libraries.DeleteLibrary;
using LibraryService.WebAPI.Features.Libraries.GetLibraries;
using LibraryService.WebAPI.Features.Libraries.GetLibrary;
using LibraryService.WebAPI.Features.Libraries.UpdateLibrary;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.WebAPI.Controllers;

[ApiController]
[Route("api/libraries")]
public class LibrariesController : ControllerBase
{
    private readonly IMediator _mediator;

    public LibrariesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var libraries = await _mediator.Send(new GetLibrariesQuery());
        return Ok(libraries);
    }

    [HttpGet("{libraryId:int}")]
    public async Task<IActionResult> Get(int libraryId)
    {
        var library = await _mediator.Send(new GetLibraryQuery(libraryId));
        return Ok(library);
    }

    [HttpPost]
    public async Task<IActionResult> Add(CreateLibraryCommand command)
    {
        var library = await _mediator.Send(command);
        return CreatedAtAction(nameof(Get), new { libraryId = library.Id }, library);
    }

    [HttpPut("{libraryId:int}")]
    public async Task<IActionResult> Update(int libraryId, UpdateLibraryCommand command)
    {
        await _mediator.Send(command with { Id = libraryId });
        return NoContent();
    }

    [HttpDelete("{libraryId:int}")]
    public async Task<IActionResult> Delete(int libraryId)
    {
        await _mediator.Send(new DeleteLibraryCommand(libraryId));
        return NoContent();
    }
}