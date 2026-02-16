namespace LinearPMBackend.DTOs.Search
{
    public class GlobalSearchResponse
    {
        public List<SearchResultItem> Tasks { get; set; } = new();
        public List<SearchResultItem> Projects { get; set; } = new();
        public List<SearchResultItem> Comments { get; set; } = new();
    }
}









