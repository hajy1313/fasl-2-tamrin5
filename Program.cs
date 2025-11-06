using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tamrin_5_fasl_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1;
            int num2;
            bool flag1 = int.TryParse(Console.ReadLine(), out num1);
            bool flag2 = int.TryParse(Console.ReadLine(), out num2);
            int x = num1 % 10;
            int y = num2 % 10;
            int z = num1 / 10;
            int c = num2 / 10;
            if (flag1 == false || flag2 == false)
            {
                Console.WriteLine("kharab kardi");
            }
            else if (num1 >= 100 && num1 <= 999 && num2 >= 100 && num2 <= 999 && x > y)
            {
                Console.WriteLine("{0} > {1}", num1, num2);
            }
            else if (num1 >= 100 && num1 <= 999 && num2 >= 100 && num2 <= 999 && y > x)
            {
                Console.WriteLine("{0} < {1}", num1, num2);
            }
            else if (num1 >= 100 && num1 <= 999 && num2 >= 100 && num2 <= 999 && z > c)
            {
                Console.WriteLine("{0} > {1}", num1, num2);
            }
            else if (num1 >= 100 && num1 <= 999 && num2 >= 100 && num2 <= 999 && c > z)
            {
                Console.WriteLine("{0} < {1}", num1, num2);
            }
            else if (num1 >= 100 && num1 <= 999 && num2 >= 100 && num2 <= 999 && num1 == num2)
            {
                Console.WriteLine("{0} = {1}", num1, num2);
            }
            else
            {
                Console.WriteLine("Error");
            }



        }
    }
}
