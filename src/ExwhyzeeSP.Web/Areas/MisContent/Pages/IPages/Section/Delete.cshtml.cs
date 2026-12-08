using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

using ExwhyzeeSP.Core.Models;

namespace ExwhyzeeSP.Web.Areas.MisContent.Pages.IPages.Section
{
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "SuperAdmin,Admin,Editor")]

    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public PageSection PageSection { get; set; }

        public async Task<IActionResult> OnGetAsync(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            PageSection = await _context.PageSections
                .Include(p => p.WebPage).FirstOrDefaultAsync(m => m.Id == id);

            if (PageSection == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            PageSection = await _context.PageSections
                .Include(p => p.PageSectionLists)
                .FirstOrDefaultAsync(p => p.Id == id);

            long? webPageId = null;
            if (PageSection != null)
            {
                webPageId = PageSection.WebPageId;
                if (PageSection.PageSectionLists != null && PageSection.PageSectionLists.Any())
                {
                    _context.PageSectionLists.RemoveRange(PageSection.PageSectionLists);
                }
                _context.PageSections.Remove(PageSection);
                await _context.SaveChangesAsync();
                TempData["success"] = "Section deleted successfully.";
            }

            if (webPageId.HasValue)
            {
                return RedirectToPage("/IPages/Main/Details", new { id = webPageId.Value });
            }

            return RedirectToPage("./Index");
        }
    }
}



