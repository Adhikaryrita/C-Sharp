using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    internal class ex7
    {
        // 'address' and 'course' are Optional Parameters because they have default values
        static void DisplayStudent(string name, string address = "Kathmandu", string course = "BCA")
        {
            Console.WriteLine("Name: " + name + " | Address: " + address + " | Course: " + course);
        }

        static void Main()
        {
            Console.WriteLine("--- Optional and Named Parameter Demo ---");

            // 1. Using Optional Parameters (only passing the required 'name')
            DisplayStudent("Ram");

            // 2. Overriding one optional parameter (passing name and address)
            DisplayStudent("Sita", "Pokhara");

            // 3. Using Named Parameters (passing values by name, skipping 'address')
            DisplayStudent("Hari", course: "BIM");

            // 4. Named Parameters in different order
            DisplayStudent(course: "CSIT", name: "Gita", address: "Butwal");

            Console.ReadKey();
        }
    }
}