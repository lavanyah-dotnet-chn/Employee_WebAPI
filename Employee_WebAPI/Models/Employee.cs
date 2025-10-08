using System.ComponentModel.DataAnnotations;
namespace EmployeeApi.Models
{
    public class Employee
    {
        [Required]
        public int Id { get; set; }
        [Required]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Name must be 3-30 characters.")]
        public string Name { get; set; }
        [Required]
        public string Department { get; set; }
        [Required]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "MobileNo must be exactly 10 digits.")]
        public string MobileNo { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; }
    }
}
