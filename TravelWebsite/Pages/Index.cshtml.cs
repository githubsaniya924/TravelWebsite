using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TravelWebsite.Data;
using TravelWebsite.Models;

namespace TravelWebsite.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _dbContext;

        public IndexModel(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IList<Tour> Tours { get; set; }

        public async Task OnGetAsync()
        {
            Tours = await _dbContext.Tours.ToListAsync();
        }
    }
}