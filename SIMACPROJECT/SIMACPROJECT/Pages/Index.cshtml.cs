using DataAccessLayer.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages
{
    public class IndexModel : PageModel
    {
        // We're not logging so this can be removed from default pages
        private readonly ILogger<IndexModel> _logger;

        private readonly MyDbContext _dbContext;

        public IndexModel(ILogger<IndexModel> logger, MyDbContext myDbContext)
        {
            _logger = logger;
            this._dbContext = myDbContext;
        }

        public void OnGet()
        {

        }

        public IActionResult OnPost()
        {
            // Retrieve the logged-in user's username
            var username = User.Identity.Name;

            var user = _dbContext.Account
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
