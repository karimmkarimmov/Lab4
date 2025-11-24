namespace CSharpLesson
{
    #region task3


    //    internal class Program
    //    {
    //        static void Main(string[] args)
    //    {
    //        _3task mt = new _3task();

    //        Console.WriteLine("Add: " + mt.Add(10, 5));
    //        Console.WriteLine("Subtract: " + mt.Subtract(10, 5));
    //        Console.WriteLine("Multiply: " + mt.Multiply(10, 5));

    //        }
    //    }
    #endregion

    #region task4
    public class Program
    {
        public static void Main()
        {
            Book myBook = new Book();   
            myBook.Author = Console.ReadLine();
            myBook.Title = Console.ReadLine();
            myBook.Pages = int.Parse(Console.ReadLine());
            Console.WriteLine($"Author: {myBook.Author}, Title: {myBook.Title}, Pages: {myBook.Pages}");

        }

    }
    #endregion


 #region task5  

 #endregion
}
