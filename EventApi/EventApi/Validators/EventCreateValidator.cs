using EventApi.DTOs.Events;
using FluentValidation;

namespace EventApi.Validators
{
    public class EventCreateValidator : AbstractValidator<EventCreateDto>
    {
        public EventCreateValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required");

            RuleFor(x => x.DateTime)
                .GreaterThan(DateTime.UtcNow).WithMessage("Event date must be in the future");

            RuleFor(x => x.Location)
                .NotEmpty().WithMessage("Location is required");
        }
    }
}
