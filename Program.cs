using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act.List6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> cities = new List<string>();
                string input;

                Console.WriteLine("Enter city names (type 'exit' to finish):");

                while (true)
                {
                    Console.Write("City: ");
                    input = Console.ReadLine();

                    if (input.ToLower() == "exit")
                        break;

                    cities.Add(input);
                }

                List<string> uniqueCities = cities.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                uniqueCities.Sort(StringComparer.OrdinalIgnoreCase);

                Console.WriteLine("\n Organized City List");
                foreach (string city in uniqueCities)
                {
                    Console.WriteLine(city);
                }
            
        }

    }
}

