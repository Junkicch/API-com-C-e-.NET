using System.Net;

namespace ProductClientHub.Exceptions.ExceptionsBase
{
    public class ErrorOnValidationException : ProductClientHubException
    {
        private readonly List<string> _error;
        public ErrorOnValidationException(List<string> errorsMessages) : base(string.Empty) {
            _error = errorsMessages;
        }

        public override List<string> GetErrors() => _error;

        public override HttpStatusCode GetHttpStatusCode() => HttpStatusCode.BadRequest;
    }
}
