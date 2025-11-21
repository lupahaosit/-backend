namespace BookmasterServer.Controller.Request
{

    public class SearchCustomersRequest(string? id, string? name)
    {
        public readonly string id = id?.Trim() ?? string.Empty;
        public readonly string name = name?.Trim() ?? string.Empty;
    }
}