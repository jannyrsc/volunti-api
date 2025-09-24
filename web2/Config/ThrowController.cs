using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using web2.Config.Exceptions;

namespace web2.Config
{
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ThrowController : ControllerBase
    {
        [Route("/error")]
        public IActionResult HandleError()
        {
            var exceptionHandlerFeature = HttpContext.Features.Get<IExceptionHandlerFeature>();
            var exceptionPathFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>(); // Captura o path original

            if (exceptionHandlerFeature is null)
            {
                return Problem();
            }

            return CriarRespostaErro(exceptionHandlerFeature.Error, exceptionPathFeature?.Path);
        }

        [Route("/error-development")]
        public IActionResult HandleErrorDevelopment([FromServices] IHostEnvironment hostEnvironment)
        {
            if (!hostEnvironment.IsDevelopment())
            {
                return NotFound();
            }

            var exceptionHandlerFeature = HttpContext.Features.Get<IExceptionHandlerFeature>();
            var exceptionPathFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>(); // Captura o path original

            if (exceptionHandlerFeature is null)
            {
                return Problem();
            }

            return CriarRespostaErro(exceptionHandlerFeature.Error, exceptionPathFeature?.Path, exibirDetalhes: true);
        }

        private IActionResult CriarRespostaErro(Exception exception, string? path, bool exibirDetalhes = false)
        {
            int statusCode = (int)HttpStatusCode.InternalServerError;
            string mensagem = "Ocorreu um erro inesperado.";
            path ??= "Caminho desconhecido"; // Define um valor padrão se o path for nulo

            if (exception is ExceptionGenerica minhaEx)
            {
                statusCode = minhaEx.StatusCode;
                mensagem = minhaEx.Message;
            }

            var response = new
            {
                status = statusCode,
                message = mensagem,
                path = path,
                details = exibirDetalhes ? exception.StackTrace : null
            };

            return StatusCode(statusCode, response);
        }
    }
}
