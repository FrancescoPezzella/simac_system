using BusinessLogicLayer.Services;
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
        private readonly UserService _userService;
        
        public string Role { get; set; } 

        public IndexModel(ILogger<IndexModel> logger, MyDbContext myDbContext, UserService userService)
        {
            _logger = logger;
            _dbContext = myDbContext;
            _userService = userService;
        }

        public async Task OnGet()
        {
            var username = User.Identity?.Name;
            Role = await _userService.GetRoleFromUsernameAsync(username);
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

            return RedirectToPage("/System/Status");
        }
    }
}
