using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    internal class ex8

    //    {
    //        // params ले एउटा array जस्तै काम गर्छ तर call गर्दा सजिलो बनाउँछ
    //        static void FindSum(params int[] numbers)
    //        {
    //            int sum = 0;
    //            foreach (int n in numbers)
    //            {
    //                sum += n;
    //            }
    //            Console.WriteLine("Sum is: " + sum);
    //        }

    //        static void Main()
    //        {
    //            // जति ओटा नम्बर पठाए पनि एउटै मेथडले काम गर्छ
    //            FindSum(10, 20);
    //            FindSum(1, 2, 3, 4, 5);
    //            FindSum(); // खाली पठाउँदा पनि एरर आउँदैन

    //            Console.ReadKey();
    //        }
    //    }
    //}
    {
        // 'params' ले गर्दा यो मेथडले एउटा वा धेरै जति पनि नम्बर लिन सक्छ
        static void MultiplyNumbers(params int[] numbers)
        {
            int result = 1;
            foreach (int n in numbers)
            {
                result *= n; // सबै नम्बरलाई गुणन (multiply) गर्ने
            }
            Console.WriteLine("Total Product: " + result);
        }

        static void Main()
        {
            Console.WriteLine("params Keyword");

            // १. तीनवटा नम्बर पठाउँदा
            MultiplyNumbers(2, 3, 4);

            // २. पाँचवटा नम्बर पठाउँदा
            MultiplyNumbers(1, 2, 3, 4, 5);

            // ३. एउटा मात्र नम्बर पठाउँदा
            MultiplyNumbers(10);

            Console.ReadKey();
        }
    }
}