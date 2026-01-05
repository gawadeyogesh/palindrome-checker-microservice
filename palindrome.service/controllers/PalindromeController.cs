using palindrome.service.schema;
using palindrome.service.services;

namespace palindrome.service.controllers
{
    public class PalindromeController
    {
        private readonly PalindromeService _service;

        public PalindromeController(PalindromeService service)
        {
            _service = service;
        }

        // TEMP: remove attribute until we confirm correct one from template
        public object Check(PalindromeRequest request)
        {
            if (request == null)
                return new ErrorResponse { Error = "invalid_request", Details = "Request body is null." };

            if (request.Text == null)
                return new ErrorResponse { Error = "invalid_request", Details = "Missing field: text" };

            if (request.Text.Length == 0)
                return new ErrorResponse { Error = "invalid_text", Details = "Text must not be empty." };

            return _service.Check(request.Text!);
        }
    }
}
