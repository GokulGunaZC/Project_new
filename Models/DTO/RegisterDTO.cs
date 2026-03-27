using System.ComponentModel.DataAnnotations;

namespace Project_new.Models.DTO
{
    public class RegisterDTO
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        public string UserName { get; set; }

        [Required]
        [DataType (DataType.Password)]
        public string Password { get; set; }

        public string[] Roles
        {
            get; set;
        }
    }
}
