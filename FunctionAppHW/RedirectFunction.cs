using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace FunctionAppHW
{
    public static class RedirectFunction
    {
        public static readonly System.Collections.Generic.Dictionary<string, string> LinkStore = ShortenFunction.LinkStore;

        [FunctionName("Redirect")]
        public static IActionResult Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "redirect")] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("Processing redirect request.");

            string code = req.Query["code"];
            log.LogInformation($"Looking for code: {code}");

            if (string.IsNullOrEmpty(code))
            {
                return new BadRequestObjectResult("Code parameter is required.");
            }

            if (LinkStore.TryGetValue(code, out string url) && !string.IsNullOrEmpty(url))
            {
                log.LogInformation($"Redirecting to: {url}");
                return new RedirectResult(url);
            }

            log.LogInformation("Short URL not found in store.");
            return new NotFoundObjectResult("Short URL not found.");
        }
    }
}
