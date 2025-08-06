using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DotNet_Project.Models
{
    public class User
    {
        //UserId, FirstName, LastName, Email, Password.
        public int UserId { get; set; }


        [Required(ErrorMessage = "Name Is Required")]
        [MinLength(3, ErrorMessage = "Name Min Length Is 3")]
        [MaxLength(15, ErrorMessage = "Name Max Length Is 15")]
        [DisplayName("First Name")]
        [Column("First Name")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Name Is Required")]
        [MinLength(3, ErrorMessage = "Name Min Length Is 3")]
        [MaxLength(15, ErrorMessage = "Name Max Length Is 15")]
        [DisplayName("Last Name")]
        [Column("Last Name")]
        public string LastName { get; set; }


        [EmailAddress(ErrorMessage = "Please Enter A Valid Email")]
        [StringLength(100, ErrorMessage = "Email Must Be Between 6 and 100", MinimumLength = 6)]
        public string Email { get; set; }


        [MaxLength(30, ErrorMessage = "Password Max Length Is 30")]
        [MinLength(8, ErrorMessage = "Password Min Length Is 8")]
        [Required(ErrorMessage = "Password Is Required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [NotMapped]
        [MaxLength(30, ErrorMessage = "Confirm Password Max Length Is 30")]
        [MinLength(8, ErrorMessage = "Confirm Password Min Length Is 8")]
        [Required(ErrorMessage = "Confirm Password Is Required")]
        [Compare("Password", ErrorMessage = "Password and Confirm Password Not Match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
