using FluentValidation;

namespace ProductHub.Application.Features.Products.Queries
{
    public sealed class GetProductsQueryValidator : AbstractValidator<GetProductsQuery>
    {
        public GetProductsQueryValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1)
                .When(x => x.PageNumber.HasValue);

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .When(x => x.PageSize.HasValue);
        }
    }
}
