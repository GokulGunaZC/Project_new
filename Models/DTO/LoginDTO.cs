using System.ComponentModel.DataAnnotations;

namespace Project_new.Models.DTO
{
    public class LoginDTO
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        public string userName {  get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string password { get; set; }
    }
}
