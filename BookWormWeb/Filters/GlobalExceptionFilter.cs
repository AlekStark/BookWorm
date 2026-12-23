using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BookWormWeb.Filters;

public class GlobalExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        // Незавершённый код — ведём на «В разработке»
        if (context.Exception is NotImplementedException)
        {
            context.Result = new RedirectToActionResult("Index", "UnderDevelopment", null);
            context.ExceptionHandled = true;
            return;
        }

        // Все остальные ошибки — на общую страницу ошибок
        context.Result = new RedirectToActionResult("Error", "UnderDevelopment", null);
        context.ExceptionHandled = true;
    }
}
