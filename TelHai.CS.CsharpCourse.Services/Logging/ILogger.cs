namespace TelHai.CS.CsharpCourse.Services.Logging
{
    public interface ILogger
    {
        static abstract Logger Instance { get; }

        static abstract Logger GetInstance(string path = "");
        static abstract void Log(string msg);
        static abstract void Log(string msg, LogLevel level);
    }
}