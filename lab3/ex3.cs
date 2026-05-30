using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    internal class ex3
    {


        
            static void Main(string[] args)
            {
                int[,] matrix = new int[3, 3];
                int sum = 0;

                // 1. Input elements for the 3x3 matrix
                Console.WriteLine("Enter elements for a 3x3 matrix:");
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        Console.Write($"Element [{i},{j}]: ");
                        matrix[i, j] = int.Parse(Console.ReadLine());
                    }
                }

                // 2. Logic to sum the diag onal elements
                // We only need one loop because diagonal elements always have i == j
                for (int i = 0; i < 3; i++)
                {
                    sum += matrix[i, i];
                }

                // 3. Display the result
                //Console.WriteLine("\n-------------------------------");
                Console.WriteLine($"Sum of Diagonal Elements: {sum}");
                //Console.WriteLine("-------------------------------");

                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
        }
    }

