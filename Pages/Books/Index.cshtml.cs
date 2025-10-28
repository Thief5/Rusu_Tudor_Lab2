using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rusu_Tudor_Lab2.Data;
using Rusu_Tudor_Lab2.Models;

namespace Rusu_Tudor_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Rusu_Tudor_Lab2.Data.Rusu_Tudor_Lab2Context _context;

        public IndexModel(Rusu_Tudor_Lab2.Data.Rusu_Tudor_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; }
        public BookData BookD { get; set; }
        public int BookID { get; set; }
        public int CategoryID { get; set; }
        
        public string TitleSort { get; set; }
        public string AuthorSort { get; set; }
        
        public string CurrentFilter { get; set; }

        public async Task OnGetAsync(int? id, int? categoryID, string sortOrder, string searchString)
        {
            BookD = new BookData();

            TitleSort = String.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            AuthorSort = sortOrder == "author" ? "author_desc" : "author";
            
            CurrentFilter = searchString;

            var booksIQ = _context.Book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories)
                .ThenInclude(b => b.Category)
                .AsNoTracking();

            // =================================================================
            // AICI ESTE CORECȚIA FINALĂ:
            // Forțăm căutarea să fie case-insensitive folosind .ToUpper()
            // =================================================================
            if (!String.IsNullOrEmpty(searchString))
            {
                string searchStringUpper = searchString.ToUpper(); // Convertim termenul de căutare o singură dată
                
                booksIQ = booksIQ.Where(s => 
                    s.Title.ToUpper().Contains(searchStringUpper) || 
                    s.Author.FirstName.ToUpper().Contains(searchStringUpper) ||
                    s.Author.LastName.ToUpper().Contains(searchStringUpper));
            }

            // Aplicăm sortarea
            switch (sortOrder)
            {
                case "title_desc":
                    booksIQ = booksIQ.OrderByDescending(s => s.Title);
                    break;
                case "author_desc":
                    booksIQ = booksIQ.OrderByDescending(s => s.Author.FullName);
                    break;
                case "author":
                    booksIQ = booksIQ.OrderBy(s => s.Author.FullName);
                    break;
                default:
                    booksIQ = booksIQ.OrderBy(s => s.Title);
                    break;
            }
            
            BookD.Books = await booksIQ.ToListAsync();

            if (id != null)
            {
                BookID = id.Value;
                Book book = BookD.Books
                    .Where(i => i.ID == id.Value).Single();
                BookD.Categories = book.BookCategories.Select(s => s.Category);
            }
        }
    }
}