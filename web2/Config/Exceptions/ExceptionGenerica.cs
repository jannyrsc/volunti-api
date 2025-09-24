namespace web2.Config.Exceptions
{
    public abstract class ExceptionGenerica(string message, int statusCode) : Exception(message)
    {
        public int StatusCode { get; } = statusCode;
    }
}
