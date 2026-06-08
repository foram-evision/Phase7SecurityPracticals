using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phase_7_SecurityPracticals
{
    public class AntiForgeryTokenPractice
    {
        public static void Run()
        {
            string serverToken = "ABC123";
            string requestToken = "ABC123";

            Console.WriteLine("Server Token: " + serverToken);
            Console.WriteLine("Request Token: " + requestToken);

            if (serverToken == requestToken)
            {
                Console.WriteLine("Request Accepted");
            }
            else
            {
                Console.WriteLine("Request Rejected");
            }
        }
    }
}
