using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    internal class ex6
    {
            // 1. Pass by Value (Copy jancha)
            public static void ModifyValue(int val)
            {
                val = 500; // Local change matra huncha
            }

            // 2. Pass by Reference (Original address jancha)
            public static void ModifyReference(ref int val)
            {
                val = 500; // Original variable nai change huncha
            }

            static void Main()
            {
                int myNumber = 25;

                Console.WriteLine("Initial Value: " + myNumber);

                // Calling Pass by Value
                ModifyValue(myNumber);
                Console.WriteLine("Value after Pass by Value: " + myNumber);

                // Calling Pass by Reference
                ModifyReference(ref myNumber);
                Console.WriteLine("Value after Pass by Reference: " + myNumber);

                Console.ReadKey();
            }
        }
    }




