namespace web2.Config.Exceptions
{
    public class RecursoNaoEncontradoException : ExceptionGenerica
    {
        public RecursoNaoEncontradoException(string message, int statusCode = 404) : base(message, statusCode)
        {
        }
    }
}
