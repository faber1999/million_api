using FluentValidation;
using Million.Api.Application.DTOs;

namespace Million.Api.Application.Validations;

public class CreateUserValidation : AbstractValidator<CreateUserRequestDto>
{
    public CreateUserValidation()
    {
        // Validations for Name
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required")
            .Length(2, 100)
            .WithMessage("Name must be between 2 and 100 characters")
            .Matches(@"^[a-zA-ZàáâäãåąčćęèéêëėįìíîïłńòóôöõøùúûüųūÿýżźñçčšžÀÁÂÄÃÅĄĆČĖĘÈÉÊËÌÍÎÏĮŁŃÒÓÔÖÕØÙÚÛÜŲŪŸÝŻŹÑßÇŒÆČŠŽ∂ð\s]+$")
            .WithMessage("Name can only contain letters and spaces")
            .Must(name => !name.Any(char.IsDigit))
            .WithMessage("Name cannot contain numbers");

        // Validations for Address
        RuleFor(x => x.Address)
            .NotEmpty()
            .WithMessage("Address is required")
            .Length(10, 200)
            .WithMessage("Address must be between 10 and 200 characters");

        // Validations for Email
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required")
            .EmailAddress()
            .WithMessage("Invalid email format")
            .MaximumLength(150)
            .WithMessage("Email cannot exceed 150 characters")
            .Must(email => email.Count(c => c == '@') == 1)
            .WithMessage("Email must contain exactly one @ symbol");

        // Validations for Phone
        RuleFor(x => x.Phone)
            .NotEmpty()
            .WithMessage("Phone is required")
            .Matches(@"^[\+]?[1-9][\d]{0,15}$")
            .WithMessage("Phone must start with a number from 1-9 and have maximum 15 digits");

        // Validations for Birthday
        RuleFor(x => x.Birthday)
            .NotEmpty()
            .WithMessage("Birthday is required")
            .Must(BeAValidAge)
            .WithMessage("Person must be between 13 and 120 years old")
            .Must(NotBeInTheFuture)
            .WithMessage("Birthday cannot be in the future");

        // Validations for password
        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required")
            .Length(8, 30)
            .WithMessage("Password must be between 10 and 30 characters");
    }

    private bool BeAValidAge(DateTime birthday)
    {
        var today = DateTime.UtcNow.Date;
        var minDate = today.AddYears(-120);
        var maxDate = today.AddYears(-13);

        return birthday.Date >= minDate && birthday.Date <= maxDate;
    }

    private bool NotBeInTheFuture(DateTime birthday)
    {
        return birthday.Date <= DateTime.UtcNow.Date;
    }
}