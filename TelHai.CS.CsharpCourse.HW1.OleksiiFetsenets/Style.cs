
namespace TelHai.CS.CsharpCourse.HW1.OleksiiFetsenets
{
    /// <summary>
    /// Helper class for printing colored text.
    /// Keeps the main code clean from formatting logic.
    /// Method names describe exactly what they do.
    /// "Flat" methods are used when no newline is required.
    /// </summary>


    public static class Style
    {


        public static void PrintRed(string msg) {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(msg);
            Console.ResetColor();
        }
        public static void PrintGreen(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(msg);
            Console.ResetColor();

        }

        public static void PrintRedFlat(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(msg);
            Console.ResetColor();
        }

        public static void PrintGreenFlat(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(msg);
            Console.ResetColor();

        }
    }
}
