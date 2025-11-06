using System.ComponentModel.DataAnnotations;

namespace BookManagementApp.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        
        [Required]
        [RegularExpression("^[A-Za-z ]+$", ErrorMessage = "Name must contain only letters.")]
        public string Name { get; set; }

        
        [Required]
        [RegularExpression("^[6-9]\\d{9}$", ErrorMessage = "Enter a valid 10-digit phone number.")]
        public string PhoneNo { get; set; }

        
        [Required]
        [RegularExpression("^(?=.*[A-Z])(?=.*[a-z])(?=.*\\d)(?=.*[@$!%*?&]).{8,}$",
            ErrorMessage = "Password must contain 8+ chars, uppercase, lowercase, number & symbol."
        )]
        public string Password { get; set; }
    }
}
