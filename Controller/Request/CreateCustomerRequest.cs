namespace BookmasterServer.Controller.Request
{
    public class CustomerRequest(string? name, string? address, string? zip, string? city, string? phone, string? email)
    {
        public readonly string name = name?.Trim() ?? string.Empty;
        public readonly string address = address?.Trim() ?? string.Empty;
        public readonly string zip = zip?.Trim() ?? string.Empty;
        public readonly string city = city?.Trim() ?? string.Empty;
        public readonly string phone = phone?.Trim() ?? string.Empty;
        public readonly string email = email?.Trim() ?? string.Empty;
    }

    public class CreateCustomerRequest(string? name, string? address, string? zip, string? city, string? phone, string? email) : CustomerRequest(name, address, zip, city, phone, email) { }

    public class UpdateCustomerRequest(string? name, string? address, string? zip, string? city, string? phone, string? email) : CustomerRequest(name, address, zip, city, phone, email) { }
}
