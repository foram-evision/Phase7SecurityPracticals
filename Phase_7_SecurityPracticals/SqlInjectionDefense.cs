using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phase_7_SecurityPracticals
{
    public class SqlInjectionDefense
    {
        public static void Run()
        {
            string email = "foram@gmail.com";

            string unsafeQuery =
                "SELECT * FROM Users WHERE Email='"
                + email + "'";

            Console.WriteLine("Unsafe Query:");
            Console.WriteLine(unsafeQuery);

            Console.WriteLine();

            string safeQuery =
                "SELECT * FROM Users WHERE Email=@Email";

            Console.WriteLine("Safe Query:");
            Console.WriteLine(safeQuery);

            Console.WriteLine();
            Console.WriteLine(
                "Parameterized queries prevent SQL Injection.");
        }
    }
}
