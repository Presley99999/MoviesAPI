namespace MoviesAPI.DTOs
{
    public class Reviews
    {
        public string Description { get; set; } = string.Empty;

        public int Rating { get; set; }

        public string CreatedBy { get; set; } = string.Empty;
    }
}