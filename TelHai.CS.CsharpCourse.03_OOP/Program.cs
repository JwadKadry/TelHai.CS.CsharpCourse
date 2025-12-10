namespace TelHai.CS.CsharpCourse._03_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Oleksii Fetsenets --- 337811889

            string userName = Environment.UserName;
            string machineName = Environment.MachineName;
            string osVersion = Environment.OSVersion.ToString();
            userName = "Oleksii Fetsenets __ 337811889";

            Console.WriteLine($"Current User: {userName}");
            Console.WriteLine($"Machine Name: {machineName}");
            Console.WriteLine($"Operating System: {osVersion}");
            Console.WriteLine("-----------------");


            Console.WriteLine("Hello, World!");
            PlayList playlist_01 = new PlayList();
            playlist_01.Name = "Chill_Out";

            PlayList playlist_02 = new PlayList();
            playlist_02.Name = "TECHNO";
            playlist_02.Id = 1000;

            PlayList playlist_03 = new PlayList("AMBIENT");

            ///init
            PlayList playlist_04 = new PlayList { Id = 1001, Name = "LOAZIT" };




        }
    }
}
