using Microsoft.EntityFrameworkCore;

namespace MvcBooks.Data;
public class MvcBooksContext(DbContextOptions<MvcBooksContext> options) : DbContext(options)
{
    public DbSet<MvcBooks.Models.Book> Book { get; set; } = default!;
}
