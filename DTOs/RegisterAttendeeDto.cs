using System.ComponentModel.DataAnnotations;

namespace Lab5_Api.DTOs
{
    public class RegisterAttendeeDto
    {
        [Required] public string Name { get; set; } = "";
        [Required, EmailAddress] public string Email { get; set; } = "";
    }
}