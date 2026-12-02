using System.Text;

namespace BasicsSession03c_
{
    internal class Program
    {
        static void Main(string[] args)
        {
        
            static void Main(string[] args)
            {
                #region Question 1 - ToUpper() Immutability
                string title1 = "clean code";
                string upperTitle = title1.ToUpper();

                Console.WriteLine(title1);
                Console.WriteLine(upperTitle);
                #endregion

                #region Question 2 - ReferenceEquals() with String Literals
                string firstTitle = "Clean Code";
                string secondTitle = "Clean Code";

                bool areSameReference = object.ReferenceEquals(firstTitle, secondTitle);
                Console.WriteLine(areSameReference);
                #endregion

                #region Question 3 - StringBuilder Append()
                StringBuilder sb = new StringBuilder();
                sb.Append("Book List");
                sb.Append(" - Updated");

                Console.WriteLine(sb.ToString());
                #endregion

                #region Question 4 - StringBuilder Replace()
                sb.Replace("Book List", "Library");
                Console.WriteLine(sb.ToString());
                #endregion

                #region Question 5 - String Concatenation (+)
                string title5 = "Clean Code";
                int pages5 = 464;

                string sentence5 = "Book: " + title5 + ", Pages: " + pages5;
                Console.WriteLine(sentence5);
                #endregion

                #region Question 6 - String Interpolation ($"...")
                string title6 = "Clean Code";
                int pages6 = 464;

                string sentence6 = $"Book: {title6}, Pages: {pages6}";
                Console.WriteLine(sentence6);
                #endregion

                #region Question 7 - string.Format()
                string title7 = "Clean Code";
                int pages7 = 464;

                string sentence7 = string.Format("Book: {0}, Pages: {1}", title7, pages7);
                Console.WriteLine(sentence7);
                #endregion

                #region Question 8 - if / else Statement
                int pages8 = 464;

                if (pages8 > 300)
                {
                    Console.WriteLine("Long Book");
                }
                else
                {
                    Console.WriteLine("Short Book");
                }
                #endregion

                #region Question 9 - Logical AND (&&)
                int pages9 = 464;
                bool isAvailable = true;

                if (pages9 > 300 && isAvailable)
                {
                    Console.WriteLine("You can borrow this book");
                }
                #endregion

                #region Question 10 - switch Statement
                string title10 = "Refactoring";

                switch (title10)
                {
                    case "Clean Code":
                        Console.WriteLine("Great choice!");
                        break;
                    case "Refactoring":
                        Console.WriteLine("Nice pick!");
                        break;
                    default:
                        Console.WriteLine("Never heard of it");
                        break;
                }
                #endregion

                #region Question 11 - Ternary Operator
                int pages11 = 464;
                string sizeLabel = pages11 > 300 ? "Long Book" : "Short Book";

                Console.WriteLine(sizeLabel);
                #endregion

                #region Question 12 - for Loop with Numbering
                string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

                for (int i = 0; i < books.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {books[i]}");
                }
                #endregion

                #region Question 13 - while Loop
                int whileIndex = 0;

                while (whileIndex < books.Length)
                {
                    Console.WriteLine(books[whileIndex]);
                    whileIndex++;
                }
                #endregion

                #region Question 14 - do-while Loop
                int count = 0;

                do
                {
                    Console.WriteLine("Checking book...");
                    count++;
                } while (count < 3);
                #endregion

                #region Question 15 - foreach Loop
                foreach (string book in books)
                {
                    Console.WriteLine(book);
                }
                #endregion

                #region Question 16 - Loop with break
                foreach (string book in books)
                {
                    if (book == "Refactoring")
                    {
                        break;
                    }

                    Console.WriteLine(book);
                }
                #endregion

                #region Question 17 - Loop with continue
                foreach (string book in books)
                {
                    if (book == "The Pragmatic Programmer")
                    {
                        continue;
                    }

                    Console.WriteLine(book);
                }
                #endregion

                #region Question 18 - PrintFirstBook() with Early return
                PrintFirstBook(books);
                PrintFirstBook(Array.Empty<string>());
                #endregion
            }

            static void PrintFirstBook(string[] books)
            {
                if (books == null || books.Length == 0)
                {
                    return;
                }

                Console.WriteLine(books[0]);
            }
        }
    }
}
    
