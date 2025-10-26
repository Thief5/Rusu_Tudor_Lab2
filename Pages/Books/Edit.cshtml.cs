using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Rusu_Tudor_Lab2.Data;
using Rusu_Tudor_Lab2.Models;

namespace Rusu_Tudor_Lab2.Pages.Books
{
    public class EditModel : BookCategoriesPageModel // Pas 1: Schimbă moștenirea
    {
        private readonly Rusu_Tudor_Lab2.Data.Rusu_Tudor_Lab2Context _context;

        public EditModel(Rusu_Tudor_Lab2.Data.Rusu_Tudor_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Pas 2: Se încarcă și categoriile
            Book = await _context.Book
                .Include(b => b.Author) // Am păstrat logica din Lab 2
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories).ThenInclude(b => b.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Book == null)
            {
                return NotFound();
            }
            
            // Pas 3: Se populează datele pentru checkbox-uri
            PopulateAssignedCategoryData(_context, Book);
            
            var authorList = _context.Author.Select(x => new
            {
                x.ID,
                FullName = x.LastName + " " + x.FirstName
            });
            
            ViewData["AuthorID"] = new SelectList(authorList, "ID", "FullName");
            ViewData["PublisherID"] = new SelectList(_context.Publisher, "ID", "PublisherName"); // Folosim singular
            return Page();
        }

        // Pas 4: Se adaugă selectedCategories ca parametru
        public async Task<IActionResult> OnPostAsync(int? id, string[] selectedCategories)
        {
            if (id == null)
            {
                return NotFound();
            }
            
            var bookToUpdate = await _context.Book
                .Include(i => i.Author)
                .Include(i => i.Publisher)
                .Include(i => i.BookCategories)
                .ThenInclude(i => i.Category)
                .FirstOrDefaultAsync(s => s.ID == id);

            if (bookToUpdate == null)
            {
                return NotFound();
            }
            
            // Am corectat i => i.Author din instrucțiuni cu i => i.AuthorID
            if (await TryUpdateModelAsync<Book>(
                bookToUpdate,
                "Book",
                i => i.Title, i => i.AuthorID,
                i => i.Price, i => i.PublishingDate, i => i.PublisherID))
            {
                UpdateBookCategories(_context, selectedCategories, bookToUpdate);
                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
            }
            
            UpdateBookCategories(_context, selectedCategories, bookToUpdate);
            PopulateAssignedCategoryData(_context, bookToUpdate);
            return Page();
        }
    }
}
