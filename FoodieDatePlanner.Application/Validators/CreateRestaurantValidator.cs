using FluentValidation;
using FoodieDatePlanner.Application.DTOs.Restaurant;

namespace FoodieDatePlanner.Application.Validators;

public class CreateRestaurantValidator : AbstractValidator<CreateRestaurantDto>
{
    public CreateRestaurantValidator()
    {
        RuleFor(x => x.CoupleId).GreaterThan(0);
        RuleFor(x => x.AreaId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CreatedBy).GreaterThan(0);
        
        When(x => !string.IsNullOrEmpty(x.Phone), () =>
        {
            RuleFor(x => x.Phone).MaximumLength(20);
        });
    }
}
