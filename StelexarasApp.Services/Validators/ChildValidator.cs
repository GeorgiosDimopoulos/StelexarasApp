using FluentValidation;

namespace StelexarasApp.Services.Validators;

public class ChildValidator : AbstractValidator<ChildDtoBase>
{
    public ChildValidator()
    {
        RuleFor(user => user.LastName)
            .NotEmpty().WithMessage("childDto last Name is required")
            .Length(3, 50).WithMessage("childDto Name must be between 3 and 50 characters");

        RuleFor(user => user.FirstName)
            .NotEmpty().WithMessage("childDto first Name is required")
            .Length(3, 50).WithMessage("childDto Name must be between 3 and 50 characters");

        RuleFor(user => user.HouseName)
            .NotEmpty().WithMessage("childDto HouseName is required")
            .Length(3, 50).WithMessage("childDto HouseName must be between 3 and 50 characters");

        RuleFor(user => user.ChildType)
            .IsInEnum()    
            .WithMessage("ChildType is required");

        RuleFor(user => user.Sex)    
            .IsInEnum();

        When(child => child.ChildType == ChildType.Kataskinotis, () =>
        {
            RuleFor(child => child.Age)        
                .InclusiveBetween(6, 15)        
                .WithMessage("Kataskinotis age must be between 6 and 15");
        });
        When(child => child.ChildType == ChildType.Ekpaideuomenos, () =>
        {
            RuleFor(child => child.Age)
                .Equal(16);
        });
    }
}

public class CreateChildValidator : AbstractValidator<CreateChildRequest>
{
    public CreateChildValidator()
    {
        Include(new ChildValidator());
    }
}

public class UpdateChildValidator : AbstractValidator<UpdateChildRequest>
{
    public UpdateChildValidator()
    {
        Include(new ChildValidator());
    }
}