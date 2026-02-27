using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projet_delta
{
    internal class Class1
    {

        public static int[] ReadNumbers(int[] arr)
        {
            Console.WriteLine("wywedete chisla s probel");

            return Console.ReadLine()!
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Where(x => int.TryParse(x, out _))
                .Select(int.Parse)
                .ToArray();

        }

        public static double FindAvg(int[] arr)
        {

            if (arr == null || arr.Length == 0)
                return 0;

            int sum = 0;

            for (int i = 0; i < arr.Length; i++)
            {


                sum += arr[i];
            }
            return (double)sum / arr.Length;
        }
        public static int FindMin(int[] arr)
        {
            int min = arr[0];
            for(int i = 1; i < arr.Length; i++)
            {
                if (arr[i] < min)
                {
                    min = arr[i];
                }
               
                
            }
            return min;

        }
        public static int FindMax(int[] arr)
        {
            int max = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] > max)
                {
                    max = arr[i];
                }


            }
            return max;
           

        }
       
    }
}
