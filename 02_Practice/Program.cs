namespace _02_Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            var valueWithn = (First: "a", Second: 5);
            for (var i = 0; i < 10; i++)
            {
                valueWithn.Second += i;
            }
            Console.WriteLine(valueWithn.Second);

        }
    }
}
