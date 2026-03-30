namespace Lab5_APi.Models
{
    public class CreateEventDto
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
