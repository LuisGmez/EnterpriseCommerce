using FluentValidation;

namespace Product.Application.Features.Products.GetProducts
{
    public class GetProductsQueryValidator
        : AbstractValidator<GetProductsQuery>
    {
        public GetProductsQueryValidator()
        {
            RuleFor(x => x.Page)
                .GreaterThanOrEqualTo(1)
                .WithMessage("Page must be greater than or equal to 1.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("Page size must be between 1 and 100.");

            RuleFor(x => x.MinPrice)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MinPrice.HasValue)
                .WithMessage("Minimum price cannot be negative.");

            RuleFor(x => x.MaxPrice)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MaxPrice.HasValue)
                .WithMessage("Maximum price cannot be negative.");

            RuleFor(x => x)
                .Must(x =>
                    !x.MinPrice.HasValue ||
                    !x.MaxPrice.HasValue ||
                    x.MaxPrice >= x.MinPrice)
                .WithMessage(
                    "Maximum price must be greater than or equal to minimum price.");

            RuleFor(x => x.SortBy)
                .Must(sortBy =>
                    string.IsNullOrWhiteSpace(sortBy) ||
                    sortBy.Equals("name", StringComparison.OrdinalIgnoreCase) ||
                    sortBy.Equals("price", StringComparison.OrdinalIgnoreCase) ||
                    sortBy.Equals("stock", StringComparison.OrdinalIgnoreCase))
                .WithMessage(
                    "SortBy must be Name, Price or Stock.");

            RuleFor(x => x.SortDirection)
                .Must(direction =>
                    string.IsNullOrWhiteSpace(direction) ||
                    direction.Equals("asc", StringComparison.OrdinalIgnoreCase) ||
                    direction.Equals("desc", StringComparison.OrdinalIgnoreCase))
                .WithMessage(
                    "SortDirection must be asc or desc.");
        }
    }
}