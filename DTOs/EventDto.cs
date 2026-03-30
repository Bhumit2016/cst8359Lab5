using System;
using System.Collections.Generic;

namespace Lab5_Api.DTOs
{
    public class EventDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime Date { get; set; }
        public string Location { get; set; } = "";
        public List<AttendeeDto> Attendees { get; set; } = new();
    }
}