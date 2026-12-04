namespace Linq2_Assinment
{

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Data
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
            #endregion

            #region Part1 Ordering 

            // ------------ Q1-------
            //var books1 = from b in BookList
            //             orderby b.Price
            //             select b;

            var books1 = BookList.OrderBy(b => b.Price);

            //foreach (var item in books1)
            //{
            //    Console.WriteLine(item);
            //}

            //--------------Q2 ----------------
            var books2 = BookList.OrderByDescending(b => b.CopiesInStock).ThenBy(b => b.Price);

            //var books2 = from b in BookList
            //             orderby b.CopiesInStock descending, b.Price ascending
            //             select b;


            //foreach (var item in books2)
            //{
            //    Console.WriteLine(item);
            //}

            // -------------Q3 ----------------

            //var books3 = BookList.OrderBy(b=> b.Genre).ThenBy(b=> b.Title);
            var books3 = from b in BookList
                         orderby b.Genre, b.Title
                         select b;

            //foreach (var item in books3)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Element Operators
            // -------------Q4 ----------------
            //var book4 = BookList.FirstOrDefault(b => b.Price > 50);
            var book4 = BookList.First(b => b.Price > 50);

            //Console.WriteLine(book4);

            // -------------Q5 ----------------
            var book5 = BookList.LastOrDefault(b => b.CopiesInStock < 0, new Book { Title = "No book found" });
            //Console.WriteLine(book5);

            // -------------Q6 ----------------
            //var book6 = BookList.Single(b => b.Price > 200);

            // --------  Because Single() expects exactly one matching element.

            //Console.WriteLine(book6);


            // ------- Q7 ----------------
            List< Book > EmptyBooks = new List<Book>();

            //var book7 = EmptyBooks.First();
            var book7 = EmptyBooks.FirstOrDefault();

            Console.WriteLine(book7);
            #endregion

            #region Casting

            //------------ Q8 ----------------
            Dictionary<long, string> book8 = BookList.Where(b => b.CopiesInStock == 0).ToDictionary(b=> b.BookId, b=> b.Title);
            //foreach (var item in book8)
            //{
            //    Console.WriteLine(item);
            //}

            var book9 = BookList.Select(b=> b.Genre).Distinct().ToHashSet();
            //foreach (var item in book9)
            //{
            //    Console.WriteLine( item);
            //}
            #endregion

            #region Part 4: Aggregate
            //------------Q10----------------

            var books10 = BookList.Where(b => b.CopiesInStock < 5).Count();
            //Console.WriteLine(books10);

            // ------------Q11----------------
            var books11 = BookList.MaxBy(b => b.Price);
            var books11_2 = BookList.MinBy(b => b.Price);
            //Console.WriteLine(books11);
            //Console.WriteLine(books11_2);

            // ------------Q12----------------


            // -------- Q13 ----------------
            var books13 = BookList.Select(b => b.Price * b.CopiesInStock).Sum();
            Console.WriteLine(books13);
            #endregion
        }

    }
}
