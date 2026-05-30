using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    internal class Ex4
    {
            static void Main(string[] args)
            {
                int[,] A = new int[3, 3];
                int[,] B = new int[3, 3];
                int[,] C = new int[3, 3];

                // 1. Input for Matrix A 
                Console.WriteLine("Enter elements for Matrix A (3x3):");
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < 3; j++)
                        A[i, j] = int.Parse(Console.ReadLine());

                // 2. Input for Matrix B
                Console.WriteLine("Enter elements for Matrix B (3x3):");
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < 3; j++)
                        B[i, j] = int.Parse(Console.ReadLine());

                // 3. Multiplication Logic (The Triple Loop)
                for (int i = 0; i < 3; i++) // Rows of A
                {
                    for (int j = 0; j < 3; j++) // Columns of B
                    {
                        C[i, j] = 0;
                        for (int k = 0; k < 3; k++) // Summing the products
                        {
                            C[i, j] += A[i, k] * B[k, j];
                        }
                    }
                } 

                // 4. Display the resulting Matrix C
                Console.WriteLine("\nResultant Matrix C (A * B):");
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        Console.Write(C[i, j] + "\t");
                    }
                    Console.WriteLine();
                }

                Console.ReadKey();
            }
        }
    }

    
