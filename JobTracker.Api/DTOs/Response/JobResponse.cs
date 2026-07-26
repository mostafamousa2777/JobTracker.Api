namespace JobTracker.Api.DTOs.Response
{
    public class JobResponse
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Company { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string Source { get; set; } = string.Empty;

        public DateTime PostedDate { get; set; }
    }
}
