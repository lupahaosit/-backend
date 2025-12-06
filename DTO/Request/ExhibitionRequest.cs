namespace BookmasterServer.DTO.Request
{
    public class ExhibitionRequest(string? name, List<string>? bookIds)
    {
        public readonly string name = name?.Trim() ?? string.Empty;
        public readonly List<string> bookIds = bookIds ?? [];
    }

    public class CreateExhibitionRequest(string? name, List<string>? bookIds) : ExhibitionRequest(name, bookIds) { }

    public class UpdateExhibitionRequest(string? name, List<string>? bookIds) : ExhibitionRequest(name, bookIds) { }
}
