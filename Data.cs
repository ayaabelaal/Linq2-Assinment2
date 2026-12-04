using System;
using System.Collections.Generic;
using System.Text;

namespace Linq2_Assinment
{
    public class Data
    {
        List<Book> BookList = new List<Book>
{
    new Book { BookId = 1, Title = "The Hobbit", Genre = "Fantasy", Price = 250, CopiesInStock = 5 },
    new Book { BookId = 2, Title = "Harry Potter", Genre = "Fantasy", Price = 300, CopiesInStock = 0 },
    new Book { BookId = 3, Title = "The Lord of the Rings", Genre = "Fantasy", Price = 450, CopiesInStock = 3 },

    new Book { BookId = 4, Title = "The Great Gatsby", Genre = "Classic", Price = 200, CopiesInStock = 4 },
    new Book { BookId = 5, Title = "Pride and Prejudice", Genre = "Classic", Price = 180, CopiesInStock = 0 },
    new Book { BookId = 6, Title = "Jane Eyre", Genre = "Classic", Price = 220, CopiesInStock = 2 },

    new Book { BookId = 7, Title = "The Silent Patient", Genre = "Thriller", Price = 280, CopiesInStock = 6 },
    new Book { BookId = 8, Title = "Gone Girl", Genre = "Thriller", Price = 320, CopiesInStock = 0 },
    new Book { BookId = 9, Title = "The Girl on the Train", Genre = "Thriller", Price = 260, CopiesInStock = 3 },

    new Book { BookId = 10, Title = "Atomic Habits", Genre = "Self-Help", Price = 350, CopiesInStock = 7 },
    new Book { BookId = 11, Title = "Deep Work", Genre = "Self-Help", Price = 290, CopiesInStock = 2 },
    new Book { BookId = 12, Title = "Think and Grow Rich", Genre = "Self-Help", Price = 240, CopiesInStock = 4 },

    new Book { BookId = 13, Title = "The Alchemist", Genre = "Adventure", Price = 230, CopiesInStock = 5 },
    new Book { BookId = 14, Title = "Robinson Crusoe", Genre = "Adventure", Price = 210, CopiesInStock = 0 },
    new Book { BookId = 15, Title = "Treasure Island", Genre = "Adventure", Price = 190, CopiesInStock = 3 }
};
    }
}
