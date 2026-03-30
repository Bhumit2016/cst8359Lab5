using System;
using System.ComponentModel.DataAnnotations;

namespace Lab5_Api.DTOs
{
    public class CreateEventDto
    {
        [Required] public string Title { get; set; } = "";
        [Required] public string Description { get; set; } = "";
        public DateTime Date { get; set; }
        [Required] public string Location { get; set; } = "";
    }
}