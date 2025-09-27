using FluentValidation;
using UserTracking.Api.Models.Requests;
using UserTracking.Behavior.Enums;

namespace UserTracking.Api.Validators
{
    public class PutUserActivityRequestValidator : AbstractValidator<PutUserActivityRequest>
    {
        public PutUserActivityRequestValidator()
        {
            RuleFor(r => r.EventType)
                .NotEmpty().WithErrorCode("InvalidEventType").WithMessage("EventType must be informed.")
                .Must(BeAValidEventType).WithErrorCode("InvalidEventType").WithMessage("Status must be a valid value: Login, Logout, Purchase");

            RuleFor(r => r.Username)
                .NotEmpty()
                .WithErrorCode("InvalidUsername")
                .WithMessage("Username must be informed.");
        }

        private bool BeAValidEventType(string eventType)
        {
            return Enum.TryParse<EventType>(eventType, ignoreCase: true, out _);
        }
    }
}
