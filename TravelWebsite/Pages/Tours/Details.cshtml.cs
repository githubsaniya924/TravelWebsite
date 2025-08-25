using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TravelWebsite.Data;
using TravelWebsite.Models;

namespace TravelWebsite.Pages.Tours
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _dbContext;

        public DetailsModel(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Tour Tour { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Tour = await _dbContext.Tours.FirstOrDefaultAsync(t => t.Id == id);

            if (Tour == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}