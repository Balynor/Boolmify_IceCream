    using System.ComponentModel.DataAnnotations;
    using System.Text.RegularExpressions;

    namespace Boolmify.Helper;
    [AttributeUsage(AttributeTargets.Property , AllowMultiple = false)]
    public class DisallowUrlAttribute:ValidationAttribute
    {
        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            if (value is string text && !string.IsNullOrWhiteSpace(text))
            {
                var urlPatern  = @"(http|https|www\.|\.com|\.ir|\.net|\.org)";
                if (Regex.IsMatch(text, urlPatern, RegexOptions.IgnoreCase))
                {
                    return new ValidationResult("matn nabaiad shamel url ya link bashad");
                }
                
            }
            return ValidationResult.Success;
        }
    }