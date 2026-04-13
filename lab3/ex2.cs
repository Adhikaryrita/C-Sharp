using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    internal class ex2

    {
        static void Main()
        {
            Console.Write("Enter size n: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Enter element {i + 1}: ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            int max = arr[0], min = arr[0];
            foreach (int val in arr)
            {
                if (val > max) max = val;
                if (val < min) min = val;
            }

            Console.WriteLine($"Maximum: {max}, Minimum: {min}");
        }
    }
}