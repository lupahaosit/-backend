using BookmasterServer.Model;


namespace BookmasterServer.Controller.Response
{
    [Serializable]
    public sealed class AuthorDetailsResponse(Author author)
    {
        public readonly string id = author.Id;
        public readonly string name = author.Name;
        public readonly string? birthDate = author.BirthDate;
        public readonly string? deathDate = author.DeathDate;
        public readonly string? bio = author.Bio;
        public readonly string? wikipedia = author.Wikipedia;
    }
}