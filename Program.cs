using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_4_String_Character_Access
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] names = new string[3];
            Console.WriteLine("Enter 3 names:");
            for (int i = 0; i < 3; i++)
            {
                Console.Write($"Name {i + 1}: ");
                string input = Console.ReadLine()?.Trim();
                while (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("Name cannot be empty. Please try again.");
                    Console.Write($"Name {i + 1}: ");
                    input = Console.ReadLine()?.Trim();
                }
                names[i] = input;
            }
            Console.WriteLine("\nName Character Analysis:");
           
            foreach (string name in names)
            {
               
                char firstChar = name[0];
                char lastChar = name[1]; 

                Console.WriteLine($"Original name: {name}");
                Console.WriteLine($"First character: {firstChar} → {char.ToUpper(firstChar)}");
                Console.WriteLine($"Last character: {lastChar} → {char.ToUpper(lastChar)}");
                Console.WriteLine(); 

            }

        }
    }
}
