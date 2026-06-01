using FluentValidation;
using _834FileParserConsole.Models;

namespace _834FileParserConsole.Validators
{
    public class N3Validator : AbstractValidator<MemPrvN3>
    {
        public N3Validator()
        {
            RuleFor(item => item.AddressLine1).NotEmpty().NotNull().WithErrorCode("N301");
        }
    }
}