using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TelHai.CS.CsharpCourse.Services.Logging
{
    public enum LogLevel
    {
        Debug = 0,
        Info = 1,
        Warning = 2,
        Error = 3,
        Fatal = 4
    }

    /// <summary>
    /// Logger
    /// </summary>
    /// <example>
    /// Logger
    /// </example>
    public class Logger : ILogger
    {
        //Field
        private static Logger instance;
        private string logFilePath = "";

        //private Logger(string logFilePath) { this.logFilePath = logFilePath; }
        private Logger()
        {
        }
        private Logger(string logFilePath)
        {
            this.logFilePath = logFilePath;
        }
        public static Logger GetInstance(string path = "")
        {

            //first call to instance 
            if (Logger.instance == null)
            {
                if (string.IsNullOrEmpty(path))
                {
                    Logger.instance = new Logger();
                }
                else
                {
                    Logger.instance = new Logger(path);
                }
            }
            return instance;
        }


        public static Logger Instance
        {
            get
            {
                //first call to instance 
                if (Logger.instance == null)
                {
                    instance = new Logger();
                }
                return instance;
            }

        }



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
