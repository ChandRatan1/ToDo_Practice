using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDo_Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string[] str1 = { "1", "1", "2" };

            StringEx str=new StringEx();
            //Console.WriteLine("Please enter any string !");
            //string input = Console.ReadLine();
            //input = input.ToLower();
            //    str.LeapYear(input);   

            //    Console.ReadLine();
            //}
            //LcfHcf lh = new LcfHcf();
            //try
            //{
            //    Console.Write("Enter First digit:");
            //    int num1 = int.Parse(Console.ReadLine());

            //    Console.Write("Enter Second digit:");
            //    int num2 = int.Parse(Console.ReadLine());
            //    int result1 =lh.Lcf(num1, num2);

            //    int result2 = lh.Hcf(num1, num2);
            //    Console.WriteLine($"Lcf=> {result1}");
            //    Console.WriteLine($"Hcf=> {result2}");
            //    Console.ReadLine();
            //}

            //catch (Exception)
            //{

            //    throw;
            //}


            //var pairs = str.TwoSumAll(input);
            //foreach (var pair in pairs)
            //{
            //    Console.WriteLine($"[{pair[0]}, {pair[1]}]");
            //}
            str.RemoveDuplicate();
            Console.ReadLine();



        }
    }
}
