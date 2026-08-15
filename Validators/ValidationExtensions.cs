using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace POS.Api.Validators;

// Small explicit helper so controllers can validate with one line instead of
// wiring up global MVC filters/auto-validation magic — keeps validation visible
// at the call site, in line with this project's flat, no-magic style.
public static class ValidationExtensions
{
    public static async Task<IActionResult?> ValidateAsync<T>(
        this ControllerBase controller, IValidator<T> validator, T request)
    {
        var result = await validator.ValidateAsync(request);
        if (result.IsValid) return null;

        return controller.BadRequest(
            result.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage }));
    }
}
