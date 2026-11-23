using FluentValidation;

namespace StelexarasApp.Services.Validators;

public class StaffValidator : AbstractValidator<StaffDtoBase>
{
    public StaffValidator()
    {
        RuleFor(x => x.LastName)
            .NotEmpty()
            .Length(2, 50);

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .Length(2, 50);

        RuleFor(x => x.PlaceName)
            .NotEmpty();

        RuleFor(x => x.Age)
            .GreaterThan(18);

        RuleFor(x => x.Sex)
            .IsInEnum();

        RuleFor(x => x.Thesi)
            .IsInEnum();
    }
}

public class CreateStaffValidator : AbstractValidator<CreateStaffRequest>
{
    public CreateStaffValidator()
    {
        Include(new StaffValidator());
    }
}

public class UpdateStaffValidator : AbstractValidator<UpdateStaffRequest>
{
    public UpdateStaffValidator()
    {
        Include(new StaffValidator());
    }
}

