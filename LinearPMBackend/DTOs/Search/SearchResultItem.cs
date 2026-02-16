namespace LinearPMBackend.DTOs.Search
{
    public class SearchResultItem
    {
        public string Type { get; set; } = string.Empty;
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Snippet { get; set; }
    }
}









