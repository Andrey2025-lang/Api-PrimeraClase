using FluentValidation;

namespace LibraryService.WebAPI.Features.Libraries.DeleteLibrary;

public class DeleteLibraryCommandValidator : AbstractValidator<DeleteLibraryCommand>
{
    public DeleteLibraryCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);
    }
}