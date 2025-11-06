using System;
namespace nivå2._4
{
    class program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Välj ett alternativ");
            Console.WriteLine("1. Subtrahera ett tal med ett annat");
            Console.WriteLine("2. Dividera ett tal med ett annat (till närmaste heltal)");
            Console.WriteLine("3. Avsluta programmet");
            int val;
            do
            {
                val = int.Parse(Console.ReadLine());
                if (val == 1)
                {
                    Console.WriteLine("Skriv din subtraktion av heltal (utan mellanslag).");
                    string subtraktion = Console.ReadLine();
                    int minusindex = subtraktion.IndexOf("-");
                    string term1 = subtraktion[..minusindex];
                    string term2 = subtraktion[(minusindex + 1)..];
                    int num1 = int.Parse(term1);
                    int num2 = int.Parse(term2);
                    int differens = num1 - num2;
                    Console.WriteLine(differens);
                }
                else if (val == 2)
                {
                    Console.WriteLine("Skriv din division av heltal (utan mellanslag).");
                    string division = Console.ReadLine();
                    int divisionsindex = division.IndexOf("/");
                    string täljare = division[..divisionsindex];
                    string nämnare = division[(divisionsindex + 1)..];
                    int num3 = int.Parse(täljare);
                    int num4 = int.Parse(nämnare);
                    int kvot = num3 / num4;
                    Console.WriteLine(kvot);
                }
                else if (val == 3)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("välj ett möjligt alternativ");
                }
                Console.WriteLine("Utför ny operation");
            }
            while (val != 3);
        }
    }
}