using SharedKernel.Results;

namespace MotoLube.API.Extensions;

internal static class ResultExtensions
{
    extension(Result result)
    {
        internal HttpValidationProblemDetails ToHttpProblemDetails(HttpRequest? request = null, string? title = null)
        {
            if (result.IsSuccess)
            {
                throw new InvalidOperationException("Cannot convert a successful result to problem details.");
            }

            string? requestUri = request?.Path.Value;

            return new HttpValidationProblemDetails
            {
                Title = title ?? "An error occurred while processing your request.",
                Type = result.Error.Type.ToString(),
                Extensions =
                {
                    ["errors"] = new Dictionary<string, string[]>
                    {
                        [result.Error.Code] = [result.Error.Description]
                    }
                },
                Instance = requestUri
            };
        }
    }
}
