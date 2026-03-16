using System.ComponentModel.DataAnnotations;

namespace UM.DAL.DTOs.Requests
{
    public class UserUpdateDto
    {
        [Required(ErrorMessage = "FullName is required")]
        public string FullName { get; set; } = null!;
    }
}
