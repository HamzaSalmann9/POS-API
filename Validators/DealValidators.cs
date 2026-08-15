using FluentValidation;
using POS.Api.DTOs;

namespace POS.Api.Validators;

public class DealItemRequestValidator : AbstractValidator<DealItemRequest>
{
    public DealItemRequestValidator()
    {
        RuleFor(x => x.ItemId).GreaterThan(0);
        RuleFor(x => x.Quantity).GreaterThan(0);
    }
}

public class CreateDealRequestValidator : AbstractValidator<CreateDealRequest>
{
    public CreateDealRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Price).GreaterThan(0);
        RuleFor(x => x.Items).NotEmpty().WithMessage("A deal needs at least one item.");
        RuleForEach(x => x.Items).SetValidator(new DealItemRequestValidator());
    }
}

public class UpdateDealRequestValidator : AbstractValidator<UpdateDealRequest>
{
    public UpdateDealRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Price).GreaterThan(0);
    }
}
