using BOOKSTORE.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BOOKSTORE
{
    internal class Program
    {
        static void Main(string[] args)
        {


            /*
             * //  EF Core packages:   -Version 8.0.26
             * //        Microsoft.EntityFrameworkCore.SqlServer   1.1
             * //        Microsoft.EntityFrameworkCore.Tools       1.1   
             * //        Microsoft.EntityFrameworkCore             1.3 
             * 
             * //  Migrations: 
             * //         Add-Migration InitialCreate  2.1
             * //         Update-Database               2.2
             * //         Remove-Migration -Force       2.3
             */


            using (var context = new BookStoreContext())
            {
                context.Database.EnsureCreated();

                Console.WriteLine("Database BOOKSTOREDB created successfully!");

                // Relationships:
                // Book => Author(Many - to - One)
                // Book => Category(Many - to - One)
                // Foreign keys auto-detected (AuthorId, CategoryId)

                // Seed sample data 

                var author = new Author
                {
                    FirstName = "George",
                    LastName = "Orwell",
                    Email = "george@example.com",
                    Bio = "Famous writer",
                    DateOfBirth = new DateTime(1903, 6, 25)
                };

                var category = new Category
                {
                    Name = "Fiction",
                    Description = "Fiction books",
                    IsActive = true
                };

                var book = new Book
                {
                    Title = "1984",
                    ISBN = "123456789",
                    Price = 100,
                    Pages = 300,
                    YearPublished = 1949,
                    InStock = true,
                    Author = author,
                    Category = category
                };

                context.Books.Add(book);
                context.SaveChanges();

                Console.WriteLine("Sample data inserted!");

            }


        }
    }
}
