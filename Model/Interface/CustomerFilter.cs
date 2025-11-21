namespace BookmasterServer.Model.Interface
{
    public sealed class CustomerFilter(string id, string name)
    {
        public readonly string id = id;
        public readonly string name = name;
    }
}