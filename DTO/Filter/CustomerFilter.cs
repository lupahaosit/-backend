namespace BookmasterServer.DTO.Filter
{
    public sealed class CustomerFilter(string id, string name)
    {
        public readonly string id = id;
        public readonly string name = name;
    }
}