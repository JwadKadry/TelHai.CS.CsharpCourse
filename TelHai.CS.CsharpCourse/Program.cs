using TelHai.CS.CsharpCourse.DataBase;
//01 using for other namespace
namespace TelHai.CS.CsharpCourse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            String s = "my first string in cSharp";
            Console.WriteLine(s);
            int a = 0;
            int b = 1;
            for (int i = 0; i < 5; i++)
            {
                a += b;
            }
            Console.WriteLine(a);
            String ss = Console.ReadLine();
            //ReadKey()
            //ReadLine()

            //dll exe binary files
            TelHai.CS.CsharpCourse.DataBase.DB dB = new DataBase.DB();
            dB.Connect();
        }
    }
}
