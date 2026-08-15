using FluentValidation;
using POS.Api.DTOs;

namespace POS.Api.Validators;

public class OpenOrderRequestValidator : AbstractValidator<OpenOrderRequest>
{
    public OpenOrderRequestValidator()
    {
        RuleFor(x => x.TableNumber).MaximumLength(20);
    }
}

public class OrderLineRequestValidator : AbstractValidator<OrderLineRequest>
{
    public OrderLineRequestValidator()
    {
        RuleFor(x => x.Quantity).GreaterThan(0);
        RuleFor(x => x)
            .Must(x => x.ItemId.HasValue ^ x.DealId.HasValue)
            .WithMessage("Each line needs exactly one of ItemId or DealId.");
    }
}

public class CreateKotRequestValidator : AbstractValidator<CreateKotRequest>
{
    public CreateKotRequestValidator()
    {
        RuleFor(x => x.Lines).NotEmpty().WithMessage("Select at least one item for the KOT.");
        RuleForEach(x => x.Lines).SetValidator(new OrderLineRequestValidator());
    }
}

public class CheckoutOrderRequestValidator : AbstractValidator<CheckoutOrderRequest>
{
    private static readonly string[] ValidMethods = { "Cash", "Card", "Other" };

    public CheckoutOrderRequestValidator()
    {
        RuleFor(x => x.DiscountPercent).InclusiveBetween(0, 100);
        RuleFor(x => x.DiscountAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.TaxPercent).InclusiveBetween(0, 100);
        RuleFor(x => x.PaymentMethod).Must(m => ValidMethods.Contains(m))
            .WithMessage("PaymentMethod must be Cash, Card, or Other.");
        RuleFor(x => x.AmountReceived).GreaterThanOrEqualTo(0).When(x => x.AmountReceived.HasValue);
    }
}
