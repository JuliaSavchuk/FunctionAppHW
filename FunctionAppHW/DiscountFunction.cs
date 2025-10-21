using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace FunctionAppHW
{
    public static class DiscountFunction
    {
        [FunctionName("Discount")]
        public static IActionResult Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "discount")] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("Processing discount request.");

            if (!double.TryParse(req.Query["price"], out double price) ||
                !double.TryParse(req.Query["discountPct"], out double discountPct) ||
                !int.TryParse(req.Query["qty"], out int qty))
            {
                return new BadRequestObjectResult("Invalid input parameters.");
            }

            if (price <= 0 || discountPct < 0 || discountPct > 100 || qty <= 0)
            {
                return new BadRequestObjectResult("Invalid parameter values.");
            }

            double discountPerItem = price * (discountPct / 100);
            double discountedPrice = price - discountPerItem;
            double finalTotal = discountedPrice * qty;

            var response = new
            {
                discountPerItem = Math.Round(discountPerItem, 2),
                finalTotal = Math.Round(finalTotal, 2)
            };

            return new OkObjectResult(response);
        }
    }
}
