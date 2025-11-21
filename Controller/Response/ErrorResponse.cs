namespace BookmasterServer.Controller.Response
{
    public class ErrorResponse(string message)
    {
        public string message = message;
    }
}
