using BookmasterServer.Model;


namespace BookmasterServer.DTO.Response
{
    [Serializable]
    public sealed class ExhibitionResponse(Exhibition exhibition)
    {
        public readonly string id = exhibition.Id;
        public readonly string name = exhibition.Name;
    }
}