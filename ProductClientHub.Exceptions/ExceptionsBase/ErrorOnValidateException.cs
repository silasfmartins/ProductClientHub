using System.Net;

namespace ProductClientHub.Exceptions.ExceptionsBase
{
    public class ErrorOnValidateException : ProductClientHubException
    {
        private readonly List<string> _errors;

        public ErrorOnValidateException(List<string> errorsMessage): base(string.Empty)
        {
            _errors = errorsMessage;
        }

        public override List<string> GetErros() => _errors;

        public override HttpStatusCode GetHttpStatusCode() => HttpStatusCode.BadRequest;
    }
}