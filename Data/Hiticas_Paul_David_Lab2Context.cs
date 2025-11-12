using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Hiticas_Paul_David_Lab2.Models;

namespace Hiticas_Paul_David_Lab2.Data
{
    public class Hiticas_Paul_David_Lab2Context : DbContext
    {
        public Hiticas_Paul_David_Lab2Context (DbContextOptions<Hiticas_Paul_David_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Hiticas_Paul_David_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Hiticas_Paul_David_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Hiticas_Paul_David_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Hiticas_Paul_David_Lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Hiticas_Paul_David_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
