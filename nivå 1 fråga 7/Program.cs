using System;

namespace nivå_1_fråga_7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("skriv ett positivt  tal");
            int tal = int.Parse(Console.ReadLine());

            while (tal >= 0)
                            {
                Console.WriteLine("skriv ett positivt  tal");
                tal = int.Parse(Console.ReadLine());
                
            }
        }
    }
}
