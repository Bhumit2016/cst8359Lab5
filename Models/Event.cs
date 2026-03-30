using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lab5_Api.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = "";

        [Required]
        public string Description { get; set; } = "";

        public DateTime Date { get; set; }

        [Required]
        public string Location { get; set; } = "";

        public List<Attendee> Attendees { get; set; } = new();
    }
}