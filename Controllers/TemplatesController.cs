using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebMarketplace.Data;
using WebMarketplace.Models;
using System.Linq;
using System.Threading.Tasks;

namespace WebMarketplace.Controllers
{
    public class TemplatesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TemplatesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var templates = _context.Templates.Include(t => t.Category);
            return View(await templates.ToListAsync());
        }
    }
}