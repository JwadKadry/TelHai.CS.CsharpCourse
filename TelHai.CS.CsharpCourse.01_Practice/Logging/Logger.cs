namespace TelHai.CS.CsharpCourse._01_Practice.Logging
{
    public enum LogLevel
    {
        Debug = 0,
        Info = 1,
        Warning = 2,
        Error = 3,
        Fatal = 4
    }

    public class Logger
    {
        public static void Log(string msg, LogLevel level)
        {
            Console.WriteLine(
                        "Log: " + msg + " " +
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") +
                        " " + level);
        }

        public static void Log(string msg)
        {
            Console.WriteLine(
                        "Log: " + msg + " " +
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
        }
    }
}
