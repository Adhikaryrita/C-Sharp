using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    internal class ex1cs
    {

        static void Main(string[] args)
        {
            // 1. Get the size of the array
            Console.Write("Enter the number of elements (n): ");
            int n = int.Parse(Console.ReadLine());

            int[] numbers = new int[n];
            int oddSum = 0;

            // 2. Input elements and check for odd numbers
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Enter element {i + 1}: ");
                numbers[i] = int.Parse(Console.ReadLine());

                // Logic: If remainder is not 0 when divided by 2, it's odd
                if (numbers[i] % 2 != 0)
                {
                    oddSum += numbers[i];
                }
            }

            // 3. Output the result
            //Console.WriteLine("\n-------------------------------");
            Console.WriteLine($"The sum of odd elements is: {oddSum}");
            //Console.WriteLine("-------------------------------");

            // Prevent console from closing immediately
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
} 