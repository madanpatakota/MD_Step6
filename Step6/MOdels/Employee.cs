using Step6.ValidationAttributes;
using System.ComponentModel.DataAnnotations;
namespace Step6.MOdels
{
    public class Employee
    {
        [Required(ErrorMessage="Name is requried")]
        public string Name { get; set; }



        [Required(ErrorMessage = "Name is requried")]
        [EmailAddress(ErrorMessage = "Please give proper email . Ex : john@_______.com")]
        [MisardEmailAttribute(ErrorMessage="Your mail is correct only . but expecting misard.com users only")]
        public string Email { get; set; }



        [Range(18,70, ErrorMessage = "please enter between 18 to 70;")]
        public int Age { get; set; }

        
        [Phone(ErrorMessage = "Please give phone number")]
        public string MobilePhoneNumber  { get; set; }

    }
}


