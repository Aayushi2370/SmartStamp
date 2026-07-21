using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartStamp.Constants;

namespace SmartStamp.Pages.Customer
{
    public class CheckSessionModel : PageModel
    {
        public JsonResult OnGet()
{
    try
    {
        var user = HttpContext.Session.GetString(SessionKeys.UserEmail);

        return new JsonResult(new
        {
            isLoggedIn = !string.IsNullOrEmpty(user)
        });
    }
    catch (Exception ex)
    {
        return new JsonResult(new
        {
            isLoggedIn = false,
            error = ex.Message
        });
    }
}
    }
}