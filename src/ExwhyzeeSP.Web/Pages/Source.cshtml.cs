using ExwhyzeeSP.Core.Dtos;
using ExwhyzeeSP.Core.Models;
using ExwhyzeeSP.Data.Contexts;
using ExwhyzeeSP.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ExwhyzeeSP.Web.Pages
{
    public class SourceModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly ISettingsService _settingsService;

        public SourceModel(ApplicationDbContext context, ISettingsService settingsService)
        {
            _context = context;
            _settingsService = settingsService;
        }

        public WebPage WebPage { get; set; }
        public string Templatechoose { get; set; }
        public SuperSetting SuperSetting { get; set; }

        public async Task<IActionResult> OnGetAsync(long? id)
        {
            var httpContext = HttpContext;
            VerificationWebDto setting = await _settingsService.ValidateWeb(httpContext);
            if (setting.SettingFound == false)
            {
                return RedirectToPage(setting.Path, new { area = setting.Area });
            }
            if (setting.Portfolio == true)
            {
                return RedirectToPage(setting.PortfolioPath);
            }

            Templatechoose = setting.SuperSetting.TemplateLayoutKey;
            SuperSetting = setting.SuperSetting;

            if (id == null)
            {
                return NotFound();
            }
            if (id == 0)
            {
                return RedirectToPage("/Contact");
            }

            WebPage = await _context.WebPages.FirstOrDefaultAsync(m => m.Id == id);

            if (WebPage == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
