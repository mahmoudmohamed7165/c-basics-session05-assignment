using System;
namespace Assignment04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Book book = new Book();

            #region Q1 
            //Console.WriteLine(book.password);
            //it is give an error because the access modifier of password is private then not accessable here


            #endregion

            #region Q2
            //Console.WriteLine(book.copiesInStock);
            // yes it's compile because the access modifier internal is accessable in any class in the project
            #endregion

            #region Q3 
            //book.Title = "Harry Potter";
            //Console.WriteLine(book.Title);
            #endregion

            #region Q4 
            //book.genre = Genre.Science;
            //Console.WriteLine(book.genre);

            #endregion

            #region Q5 

            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.NonFiction);
            //Console.WriteLine((int)Genre.Science);
            #endregion

            #region Q6 
            //int genreNumber = 1;
            //Genre genre = (Genre)genreNumber;
            //Console.WriteLine(genre);
            #endregion

            #region Q7 
            //Genre genre = Genre.Fiction;
            //string stringgenre = genre.ToString();
            //Console.WriteLine(stringgenre);
            #endregion

            #region Q8 
            //string  genreText = "Science";
            // Genre parsed = Enum.Parse<Genre>(genreText);
            // Console.WriteLine(parsed);
            #endregion

            #region Q9 
            //string genreText = "Mystery";
            //bool flag = Enum.TryParse(genreText, out Genre result);
            //if (flag) 
            //    Console.WriteLine(result);
            //else
            //    Console.WriteLine("Unknown genre");

            #endregion

        }
    }
}
