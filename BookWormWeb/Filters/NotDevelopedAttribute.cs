using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BookWormWeb.Filters;

/// <summary>
/// Помечает экшен как незавершённый: любой переход перенаправляет
/// на страницу «В разработке», код экшена не выполняется.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public class NotDevelopedAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        context.Result = new RedirectToActionResult("Index", "UnderDevelopment", null);
    }
}
