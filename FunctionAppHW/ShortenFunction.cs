using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace FunctionAppHW
{
    public static class ShortenFunction
    {
        public static readonly System.Collections.Generic.Dictionary<string, string> LinkStore = new();

        [FunctionName("Shorten")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "shorten")] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("Processing shorten request.");

            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            dynamic data = JsonConvert.DeserializeObject(requestBody);
            string url = data?.url;

            if (string.IsNullOrEmpty(url))
            {
                return new BadRequestObjectResult("URL is required.");
            }

            string code = Guid.NewGuid().ToString("N").Substring(0, 6);
            string baseUrl = $"{req.Scheme}://{req.Host}";
            string shortUrl = $"{baseUrl}/api/redirect?code={code}";

            log.LogInformation($"Storing code: {code}, URL: {url}");
            LinkStore[code] = url;

            return new OkObjectResult(shortUrl);
        }
    }
}
