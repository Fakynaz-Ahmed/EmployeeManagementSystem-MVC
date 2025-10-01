using System.ComponentModel.DataAnnotations;

namespace Demo.Presentation.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }=string.Empty;

        [DataType(DataType.Password)]
        public string Password { get; set; }= string.Empty;

        public bool RememberMe { get; set; }    
    }
}
