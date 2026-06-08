using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phase_7_SecurityPracticals
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SqlInjectionDefense.Run();
            AntiForgeryTokenPractice.Run();
            DoS_DDoS_Awareness.Run();

            Console.ReadLine();
        }
    }
}
