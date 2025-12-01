namespace BookmasterServer.DTO.Response
{
    public class IsIssuedResponse(bool isIssued, bool byCustomer)
    {
        public bool isIssued = isIssued;
        public bool byCustomer = byCustomer;
    }
}
