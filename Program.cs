namespace projet_delta
{




    internal class Program

    {
        
      

     
        static void Main(string[] args)
        {
            int[] numbers = Class1.ReadNumbers(new int[0]);
            double average = Class1.FindAvg(numbers);
            int min = Class1.FindMin(numbers);
            int max = Class1.FindMax(numbers);
            Console.WriteLine($"Average: {average}");
            Console.WriteLine($"Min: {min}");
            Console.WriteLine($"Max: {max}");
        }
    }
}
