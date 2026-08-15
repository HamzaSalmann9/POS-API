using FluentValidation;
using POS.Api.DTOs;

namespace POS.Api.Validators;

public class UpdateSettingRequestValidator : AbstractValidator<UpdateSettingRequest>
{
    public UpdateSettingRequestValidator()
    {
        RuleFor(x => x.Value).NotNull().MaximumLength(200);
    }
}
