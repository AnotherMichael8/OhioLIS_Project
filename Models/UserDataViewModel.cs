using System.ComponentModel.DataAnnotations;

namespace OhioLIS_Project.Models
{
    public class UserDataViewModel
    {
        [Key]
        public string Id { get; set; }

        [Required(ErrorMessage = "First name is required.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; }

        [Range(0, 300, ErrorMessage = "Please enter a valid age.")]
        public int? Age { get; set; }

        public string? Hometown { get; set; }
    }
}
