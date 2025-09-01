using Microsoft.EntityFrameworkCore;
using NotesApi.Model.Entities;

namespace NotesApi.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Note> Notes { get; set; }
    }
}
