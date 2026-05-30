using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{ 
    internal class ex10
    {
        static void Main()
        {
            int[,] mat = new int[3, 3];
            int det;

            // युजरबाट ३x३ म्याट्रिक्सका एलिमेन्टहरू लिने
            Console.WriteLine("Enter elements for 3x3 Matrix:");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"Element [{i},{j}]: ");
                    mat[i, j] = int.Parse(Console.ReadLine());
                }
            }

            // Determinant निकाल्ने Standard Formula:
            // a(ei - fh) - b(di - fg) + c(dh - eg)
            det = mat[0, 0] * (mat[1, 1] * mat[2, 2] - mat[1, 2] * mat[2, 1])
                - mat[0, 1] * (mat[1, 0] * mat[2, 2] - mat[1, 2] * mat[2, 0])
                + mat[0, 2] * (mat[1, 0] * mat[2, 1] - mat[1, 1] * mat[2, 0]);

            Console.WriteLine("\n----------------------------");
            Console.WriteLine("Determinant of the Matrix: " + det);
            Console.WriteLine("----------------------------");

            Console.ReadKey();
        }
    }

}
