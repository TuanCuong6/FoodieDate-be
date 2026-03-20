using FluentValidation;
using FoodieDatePlanner.Application.DTOs.Area;

namespace FoodieDatePlanner.Application.Validators;

/// <summary>
/// Validator cho CreateAreaDto - tuân theo Single Responsibility Principle
/// </summary>
public class CreateAreaValidator : AbstractValidator<CreateAreaDto>
{
    public CreateAreaValidator()
    {
        RuleFor(x => x.CoupleId)
            .GreaterThan(0)
            .WithMessage("CoupleId phải lớn hơn 0");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Tên khu vực không được để trống")
            .MaximumLength(100)
            .WithMessage("Tên khu vực không được vượt quá 100 ký tự");
    }
}
