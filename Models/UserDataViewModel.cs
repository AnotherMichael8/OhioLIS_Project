using System.ComponentModel.DataAnnotations;

namespace OhioLIS_Project.Models
{
    public class UserDataViewModel
    {
        [Key]
        public string Id { get; set; }
        [Required(ErrorMessage = "Title is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        public string Title { get; set; }
        [Range(0, 300, ErrorMessage = "Please enter a valid age.")]
        public int? Age { get; set; }
        public string? Hometown { get; set; }
    }
}
