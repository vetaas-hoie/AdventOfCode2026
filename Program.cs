
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace AdventOfCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] a = ReadFile();

            string[] b = FindModes(a);

            //Console.WriteLine(string.Join(Environment.NewLine, b));
            //Console.ReadKey();
            Console.WriteLine("De tre hyppigste verdiene:");
            Console.WriteLine(b[0]);
            Console.WriteLine(b[1]);
            Console.WriteLine(b[2]);

            Int32 sum = Int32.Parse(b[0]) * Int32.Parse(b[1]) * Int32.Parse(b[2]);


            Console.WriteLine("Multiplisert: " + sum);
            Console.WriteLine();
            Console.WriteLine("De tre færreste verdiene:");
            Console.WriteLine(b[b.Length-1]);
            Console.WriteLine(b[b.Length-2]);
            Console.WriteLine(b[b.Length-3]);

            Int32 sum2 = Int32.Parse(b[b.Length-1]) * Int32.Parse(b[b.Length-2]) * Int32.Parse(b[b.Length-3]);

            Console.WriteLine("Multiplisert: " + sum2);

        }


        static string[] FindModes(string[] a) {
            return a.GroupBy(x => x)
           .OrderByDescending(g => g.Count())
           .ThenBy(g => g.Key)
           .Select(g => g.Key)
           .ToArray();


        }



        static string[] ReadFile()
        {

            Console.WriteLine("Reading File: ");
            //string[] a = (string[])File.ReadAllLines("C:\\Users\\avetaash\\source\\repos\\AdventOfCode2024\\text.txt");
            string[] a = (string[])File.ReadAllLines(Directory.GetCurrentDirectory() + "\\..\\..\\..\\text.txt");
            Console.WriteLine("Total lines: " + a.Length);

            Console.ReadKey();
            return a;
        }




    }
}
