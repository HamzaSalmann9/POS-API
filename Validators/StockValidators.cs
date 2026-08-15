using FluentValidation;
using POS.Api.DTOs;

namespace POS.Api.Validators;

public class CreateStockCountRequestValidator : AbstractValidator<CreateStockCountRequest>
{
    public CreateStockCountRequestValidator()
    {
        RuleFor(x => x.ItemId).GreaterThan(0);
        RuleFor(x => x.CountedQuantity).GreaterThanOrEqualTo(0);
    }
}

public class CreateStockPurchaseRequestValidator : AbstractValidator<CreateStockPurchaseRequest>
{
    public CreateStockPurchaseRequestValidator()
    {
        RuleFor(x => x.ItemId).GreaterThan(0);
        RuleFor(x => x.QuantityReceived).GreaterThan(0);
        RuleFor(x => x.TotalCost).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Notes).MaximumLength(200);
    }
}
