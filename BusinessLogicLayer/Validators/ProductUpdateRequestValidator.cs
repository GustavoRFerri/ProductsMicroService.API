using FluentValidation;

namespace ProductsMicroService.API.BusinessLogicLayer.DTO;

public class ProductUpdateRequestValidator : AbstractValidator<ProductUpdateRequest>
{
    public ProductUpdateRequestValidator()
    {

        RuleFor(x => x.ProductID)
         .NotEmpty()
         .WithMessage("Product name is required.");

        RuleFor(x => x.ProductName)
            .NotEmpty()
            .WithMessage("Product name is required.");

        RuleFor(x => x.Category)
            .IsInEnum()
            .WithMessage("Category must be a valid enum value.");

        RuleFor(x => x.UnitPrice)
        .InclusiveBetween(0, double.MaxValue).WithMessage($"Unit price should be between 0 and maximum value{double.MaxValue}");
        // .GreaterThanOrEqualTo(0)
        //.WithMessage("Unit price must be greater than or equal to 0.");

        RuleFor(x => x.StockQuantity)
        .InclusiveBetween(0, int.MaxValue).WithMessage($"Stock quantity should be between 0 and maximum value{int.MaxValue}");
        //.GreaterThanOrEqualTo(0)
        //.WithMessage("Stock quantity must be greater than or equal to 0.");
    }
}