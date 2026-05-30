using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    internal class ex9
    {
        static void Main()
        {
            // १. एउटा Array मा केही नम्बरहरू राख्ने
            int[] arr = { 2, 5, 8, 9, 11, 13, 15, 17, 20 };

            Console.WriteLine("Prime numbers in the array are:");

            // २. Array को हरेक नम्बरलाई एक-एक गरी चेक गर्न Loop लगाउने
            foreach (int num in arr)
            {
                int count = 0;

                // ३. Prime चेक गर्ने साधारण तरिका (१ देखि त्यही नम्बर सम्म भाग गरेर हेर्ने)
                for (int i = 1; i <= num; i++)
                {
                    if (num % i == 0)
                    {
                        count++;
                    }
                }

                // ४. यदि भाग जाने संख्या (factors) ठ्याक्कै २ ओटा मात्र छ भने त्यो Prime हो
                if (count == 2)
                {
                    Console.Write(num + " ");
                }
            }

            Console.ReadKey();
        }
    }
}
