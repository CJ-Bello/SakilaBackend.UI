namespace SakilaBackend.UI.Models.DTO
{
    public class FilmDto
    {
        public int FilmId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
    }
}
