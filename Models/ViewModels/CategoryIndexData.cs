using System.Collections.Generic;
using Rusu_Tudor_Lab2.Models;

namespace Rusu_Tudor_Lab2.ViewModels
{
    public class CategoryIndexData
    {
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Book> Books { get; set; }
    }
}