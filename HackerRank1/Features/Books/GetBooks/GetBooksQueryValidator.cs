using FluentValidation;

namespace LibraryService.WebAPI.Features.Books.GetBooks;

public class GetBooksQueryValidator : AbstractValidator<GetBooksQuery>
{
    public GetBooksQueryValidator()
    {
        RuleFor(x => x.LibraryId)
            .GreaterThan(0);
    }
}