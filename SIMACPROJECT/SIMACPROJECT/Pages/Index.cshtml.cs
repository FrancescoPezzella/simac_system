using DataAccessLayer.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages
{
    public class IndexModel : PageModel
    {
        // I think this can be removed, idk what it is for or who added this // Franc
        private readonly ILogger<IndexModel> _logger;

        private readonly MyDbContext _dbContext;


        public IndexModel(ILogger<IndexModel> logger, MyDbContext myDbContext)
        {
            _logger = logger; // I think this can be removed
            this._dbContext = myDbContext;
        }

        public void OnGet()
        {

        }

        public IActionResult OnPost()
        {
            //Idk if this is needed
            //if (!User.Identity.IsAuthenticated)
            //{
            //    return RedirectToPage("/Account/LogIn");
            //}

            // Retrieve the logged-in user's username
            var username = User.Identity.Name;

            var user = _dbContext.AppUser
                .Where(u => u.Username == username)
                .Select(u => new { u.Id, u.Username })
                .FirstOrDefault();

            if (user == null)
            {
                return RedirectToPage("/Account/LogIn");
            }

            return RedirectToPage("/System/Status-System");
        }
    }
}
