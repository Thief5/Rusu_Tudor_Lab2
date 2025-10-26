using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rusu_Tudor_Lab2.Data;
using Rusu_Tudor_Lab2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rusu_Tudor_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Rusu_Tudor_Lab2Context _context;

        public IndexModel(Rusu_Tudor_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Book = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author) // Asigură-te că linia asta e aici
                .ToListAsync();
        }
    }
}