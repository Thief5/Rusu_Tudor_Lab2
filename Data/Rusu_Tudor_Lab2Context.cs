using Microsoft.EntityFrameworkCore;
using Rusu_Tudor_Lab2.Models;

namespace Rusu_Tudor_Lab2.Data
{
    public class Rusu_Tudor_Lab2Context : DbContext
    {
        public Rusu_Tudor_Lab2Context (DbContextOptions<Rusu_Tudor_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Book> Book { get; set; } = default!;
        public DbSet<Publisher> Publisher { get; set; }
        public DbSet<Author> Author { get; set; }
        public DbSet<Category> Category { get; set; } 
        public DbSet<BookCategory> BookCategory { get; set; }
        
        // Linii noi adăugate pentru Lab 5
        public DbSet<Member> Member { get; set; } 
        public DbSet<Borrowing> Borrowing { get; set; }
    }
}