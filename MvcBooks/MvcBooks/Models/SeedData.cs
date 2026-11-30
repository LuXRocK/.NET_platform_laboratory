using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcBooks.Data;
using System;
using System.Linq;

namespace MvcBooks.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new MvcBooksContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<MvcBooksContext>>()))
        {
            // Look for any books.
            if (context.Book.Any())
            {
                return;   // DB has been seeded
            }
            context.Book.AddRange(
                new Book
                {
                    Title = "1984",
                    Author = "George Orwell",
                    ReleaseDate = new DateTime(1949, 6, 8),
                    Genre = "Dystopian Fiction",
                    Price = 34.99M
                },
                new Book
                {
                    Title = "The Hobbit",
                    Author = "J.R.R. Tolkien",
                    ReleaseDate = new DateTime(1937, 9, 21),
                    Genre = "Fantasy",
                    Price = 39.90M
                },
                new Book
                {
                    Title = "Harry Potter and the Philosopher's Stone",
                    Author = "J.K. Rowling",
                    ReleaseDate = new DateTime(1997, 6, 26),
                    Genre = "Fantasy",
                    Price = 44.99M
                },
                new Book
                {
                    Title = "Dune",
                    Author = "Frank Herbert",
                    ReleaseDate = new DateTime(1965, 8, 1),
                    Genre = "Science Fiction",
                    Price = 59.99M
                },
                new Book
                {
                    Title = "Solaris",
                    Author = "Stanislaw Lem",
                    ReleaseDate = new DateTime(1961, 1, 1),
                    Genre = "Science Fiction",
                    Price = 29.99M
                }
            );
            context.SaveChanges();
        }
    }
}
