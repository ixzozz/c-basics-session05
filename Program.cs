using System;

namespace BookTask
{
    class Program
    {
        static void Main(string[] args)

        {
            // Q01
            {
                Book mybook = new Book();
                // Console.WriteLine(mybook.password); // mst5dmen (private) fa bygeb erorr
            }

            // Q02
            {
                Book mybook = new Book();
                Console.WriteLine(mybook.copiesInStock);
            }

            // Q03
            {
                Book mybook = new Book();
                mybook.Title = "programming";
                Console.WriteLine(mybook.Title);
            }

            // Q04
            {
                Book book = new Book();
                book.Genre = Genre.Science;
                Console.WriteLine(book.Genre);
            }

            // Q05
            {
                Console.WriteLine((int)Genre.Fiction);
                Console.WriteLine((int)Genre.NonFiction);
                Console.WriteLine((int)Genre.Science);
            }


            // Q06
            {
                int genreNumber = 1;

                Genre genre = (Genre)genreNumber;

                Console.WriteLine(genre);
            }

            {
                // Q07

                Genre genre = Genre.Fiction;
                string genrestring = genre.ToString();
                Console.WriteLine(genre);


            }


        }
    }
}
    
