using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;

namespace MiddlewareFiltersApi.Filters;

public class ResponseSizeFilter : ActionFilterAttribute
{
    public override void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.Result is ObjectResult objectResult)
        {
            var json = JsonSerializer.Serialize(objectResult.Value);

            if (json.Length > 200)
            {
                throw new Exception("Response is larger than 200 characters.");
            }
        }
        else if (context.Result is JsonResult jsonResult)
        {
            var json = JsonSerializer.Serialize(jsonResult.Value);

            if (json.Length > 200)
            {
                throw new Exception("Response is larger than 200 characters.");
            }
        }
        else if (context.Result is ContentResult contentResult)
        {
            var content = contentResult.Content ?? string.Empty;

            if (content.Length > 200)
            {
                throw new Exception("Response is larger than 200 characters.");
            }
        }

        base.OnActionExecuted(context);
    }
}