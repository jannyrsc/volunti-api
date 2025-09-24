namespace web2.Config.Exceptions
{
    public class ViolacaoDeRegraException : ExceptionGenerica
    {
        public ViolacaoDeRegraException(string message, int statusCode = 400) : base(message, statusCode)
        {
        }
    }
}
