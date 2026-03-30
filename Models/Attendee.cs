using System.ComponentModel.DataAnnotations;

namespace Lab5_Api.Models
{
    public class Attendee
    {
        // string Id as per your Assignment 2 style
        [Key]
        public string Id { get; set; } = System.Guid.NewGuid().ToString("N");

        [Required]
        public string Name { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        // Foreign key
        public int EventId { get; set; }
        public Event? Event { get; set; }
    }
}