using System.ComponentModel.DataAnnotations;

namespace P1.Classes
{
    public class Student
    {
        [Required(ErrorMessage ="{0} can't be empty or null.")]
        public string Name { get; set; }
        public int? Age { get; set; }

        [EmailAddress(ErrorMessage ="{0} can't be empty or null.")]
        public string? Email { get; set; }

        [Range(0,100,ErrorMessage="Marks should be in the range between {1} and {0}")]
        public int? Marks { get; set; }
    }
}
