using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phase_7_SecurityPracticals
{
    public class DoS_DDoS_Awareness
    {
        public static void Run()
        {
            Console.WriteLine("DoS Attack:");

            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine(
                    $"Request {i} from Single Attacker");
            }

            Console.WriteLine();

            Console.WriteLine("DDoS Attack:");

            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine(
                    $"Request {i} from Multiple Attackers");
            }

            Console.WriteLine();

            Console.WriteLine(
                "Use Rate Limiting to mitigate attacks.");
        }
    }
}
