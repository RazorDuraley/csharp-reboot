using System.Diagnostics.Tracing;

class Program
{


    static void Main()
    {
        String result=String.Empty;
        for (int i = 1; i < 101; i++)
        {
            var piska = i.ToString();
            result = i switch
            {
                int n when n % 15 == 0 => "FizzBuzz",
                int n when n % 5 == 0 => "Buzz",
                int n when n % 3 == 0 => "Fizz",
                _ => i.ToString()
            };
            if (piska.Contains("7")) result=String.Concat(result, "*7");
            Console.WriteLine(result);
        }
        
    }
}