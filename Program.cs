namespace projet_delta
{




    internal class Program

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

     
        static void Main(string[] args)
        {

        }
    }
}
