using System.ComponentModel.DataAnnotations;

namespace OhioLIS_Project.Models
{
    public class UserDataViewModel
    {
        [Key]
        public string Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Title { get; set; }
        public int? Age { get; set; }
        public string? Hometown { get; set; }
    }
}
