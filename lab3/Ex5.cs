using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    internal class Ex5
    {


            static void Main(string[] args)
            {
                // 1. Declaration: Define an array that will hold 3 integer arrays
                int[][] jagged = new int[3][];

                // 2. Initialization: Each row gets a different size
                jagged[0] = new int[] { 1, 2 };             // 2 elements
                jagged[1] = new int[] { 10, 20, 30, 40 };    // 4 elements
                jagged[2] = new int[] { 100, 200, 300 };     // 3 elements

                // 3. Displaying the elements
                Console.WriteLine("Displaying Jagged Array Elements:");
                Console.WriteLine("-------------------------------");

                for (int i = 0; i < jagged.Length; i++)
                {
                    Console.Write($"Row {i}: ");
                    for (int j = 0; j < jagged[i].Length; j++)
                    {
                        // Use \t for even spacing
                        Console.Write(jagged[i][j] + "\t");
                    }
                    Console.WriteLine(); // Move to next line after each row
                }

                Console.WriteLine("-------------------------------");
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
        }
}
