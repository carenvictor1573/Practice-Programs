using System.ComponentModel.DataAnnotations;
using PracticePrograms.Classes;

namespace P1.Classes
{
    public class Student
    {
        [Required(ErrorMessage ="{0} can't be empty or null.")]
        public string Name { get; set; }

        [AgeValidation(ErrorMessage="{0} is not a valid age. Enter age between 18 and 60")]
        public int? Age { get; set; }

        [EmailAddress(ErrorMessage ="{0} can't be empty or null.")]
        public string? Email { get; set; }

        [Range(0,100,ErrorMessage="Marks should be in the range between {1} and {0}")]
        public int? Marks { get; set; }

        public string? Password { get; set; }

        [CompareProp("Password",ErrorMessage ="{0} and {1} do not match. Re-enter the password.")]
        public string? ConfirmPassword { get; set; }
    }
}
