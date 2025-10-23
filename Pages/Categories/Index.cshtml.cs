using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Hiticas_Paul_David_Lab2.Data;
using Hiticas_Paul_David_Lab2.Models;

namespace Hiticas_Paul_David_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Hiticas_Paul_David_Lab2.Data.Hiticas_Paul_David_Lab2Context _context;

        public IndexModel(Hiticas_Paul_David_Lab2.Data.Hiticas_Paul_David_Lab2Context context)
        {
            _context = context;
        }

        public IList<Category> Category { get;set; } = default!;
        public BookData BookD { get; set; }
        public int BookID { get; set; }
        public int CategoryID { get; set; }
        public async Task OnGetAsync(int? id, int? categoryID)
        {
            BookD = new BookData();

            //se va include Author conform cu sarcina de la lab 2
            BookD.Books = await _context.Book
            .Include(b => b.Publisher)
            .Include(b => b.BookCategories)
            .ThenInclude(b => b.Category)
            .AsNoTracking()
            .OrderBy(b => b.Title)
            .ToListAsync();
            if (id != null)
            {
                BookID = id.Value;
                Book book = BookD.Books
                .Where(i => i.ID == id.Value).Single();
                BookD.Categories = book.BookCategories.Select(s => s.Category);
            }
        }
        public async Task OnGetAsync()
        {
            Category = await _context.Category.ToListAsync();
        }
    }
}
