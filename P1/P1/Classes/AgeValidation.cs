using System.ComponentModel.DataAnnotations;

namespace PracticePrograms.Classes
{
    public class AgeValidation:ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value == null)
                return true;

            int age = Convert.ToInt32(value);

            if (age >= 18 && age <= 60)
                return true;

            return false;
        }
    }
}
