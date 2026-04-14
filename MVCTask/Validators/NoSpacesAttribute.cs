using System.ComponentModel.DataAnnotations;

namespace MVCTask.Validators
{
    /// <summary>
    /// Custom Validation: يمنع وجود مسافات في النص
    /// </summary>
    public class NoSpacesAttribute : ValidationAttribute
    {
        public NoSpacesAttribute()
        {
            ErrorMessage = "This field must not contain spaces.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is string str && str.Contains(' '))
            {
                return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }
    }

    /// <summary>
    /// Custom Validation: يتحقق من أن العمر بين حدين معينين
    /// </summary>
    public class AgeRangeAttribute : ValidationAttribute
    {
        private readonly int _min;
        private readonly int _max;

        public AgeRangeAttribute(int min, int max)
        {
            _min = min;
            _max = max;
            ErrorMessage = $"Age must be between {min} and {max}.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is int age)
            {
                if (age < _min || age > _max)
                    return new ValidationResult(ErrorMessage);
            }
            return ValidationResult.Success;
        }
    }

    /// <summary>
    /// Custom Validation: يتحقق من أن الاسم لا يبدأ برقم
    /// </summary>
    public class NotStartWithNumberAttribute : ValidationAttribute
    {
        public NotStartWithNumberAttribute()
        {
            ErrorMessage = "Name must not start with a number.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is string str && str.Length > 0 && char.IsDigit(str[0]))
            {
                return new ValidationResult(ErrorMessage);
            }
            return ValidationResult.Success;
        }
    }
}
