using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace PracticePrograms.Classes
{
    public class CompareProp:ValidationAttribute
    {
        string PropertyName;
        public CompareProp(string propertyname)
        {
            PropertyName=propertyname;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            PropertyInfo property=validationContext.ObjectType.GetProperty(PropertyName);
            object? otherValue = property?.GetValue(validationContext.ObjectInstance);

            if (value?.ToString() == otherValue?.ToString())
                return ValidationResult.Success;

            return new ValidationResult(ErrorMessage);
        }
    }
}
