using System.ComponentModel.DataAnnotations;

namespace Bumbo.Web.Helpers
{
    public class MustEqualOtherPropertyValidator : ValidationAttribute
    {
        public string Value { get; }
        
        public MustEqualOtherPropertyValidator(string value)
        {
            Value = value;
        }

        public string GetErrorMessage() => "Waarde komt niet overheen met opgegeven waarde"; 

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string thisValue = (string)validationContext.ObjectInstance;

            if (thisValue != value)
            {
                return new ValidationResult(GetErrorMessage());
            }
            
            return ValidationResult.Success;
        }
    }
}