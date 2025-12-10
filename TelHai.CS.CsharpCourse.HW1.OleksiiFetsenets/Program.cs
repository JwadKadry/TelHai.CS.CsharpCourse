namespace TelHai.CS.CsharpCourse.HW1.OleksiiFetsenets
{
    internal class Program
    {
        static public class Test
        {
            private static void TestSong(
                string description,
                string? title,
                string? artist,
                int year,
                double duration,
                Genere genere)
            {
                Console.WriteLine($"Testing: {description}");
                try
                {
                    // we *want* to allow null here to test validation
                    Song s = new Song(title!, artist!, year, duration, genere);
                    Style.PrintGreen($"Success: {s}");
                }
                catch (Exception e)
                {
                    Style.PrintRed($"Exception: {e.Message}");
                }
                Console.WriteLine();
            }

            private static void TestPlaylist(
                string description,
                string? name,
                List<Song>? songs,
                bool useNameOnly)
            {
                Console.WriteLine($"Testing: {description}");
                try
                {
                    Playlist pl;

                    if (useNameOnly)
                    {
                        // test ctor(string)
                        pl = new Playlist(name!);
                    }
                    else
                    {
                        // test ctor(string, List<Song>)
                        pl = new Playlist(name!, songs!);
                    }

                    Style.PrintGreen($"Success: {pl}");
                }
                catch (Exception e)
                {
                    Style.PrintRed($"Exception: {e.Message}");
                }
                Console.WriteLine();
            }

            public static void runSongTests()
            {
                TestSong("Title is null", null, "Kerala Dust", 2023, 5.22, Genere.Electronic);
                TestSong("Title is empty", "", "Kerala Dust", 2023, 5.22, Genere.Electronic);
                TestSong("Title 2 whitespace", "  ", "Kerala Dust", 2023, 5.22, Genere.Electronic);
                TestSong("Title length 1", "A", "Kerala Dust", 2023, 5.22, Genere.Electronic);
                TestSong("Artist is null", "Violet Drive", null, 2023, 5.22, Genere.Electronic);
                TestSong("Year too small", "Violet Drive", "Kerala Dust", 1899, 5.22, Genere.Electronic);
                TestSong("Year too big", "Violet Drive", "Kerala Dust", 2026, 5.22, Genere.Electronic);
                TestSong("Duration zero", "Violet Drive", "Kerala Dust", 2023, 0, Genere.Electronic);
                TestSong("Duration too big", "Violet Drive", "Kerala Dust", 2023, 21, Genere.Electronic);
                TestSong("Invalid genre", "Violet Drive", "Kerala Dust", 2023, 5.22, (Genere)999);
                TestSong("All good", "Violet Drive", "Kerala Dust", 2023, 5.22, Genere.Electronic);

                TestPlaylist("Valid name only", "Chill Mix", null, true);
                TestPlaylist("Invalid short name", "Hi", null, true);

                List<Song> s = new List<Song>();
                TestPlaylist("Valid with song list", "Relax", s, false);
                TestPlaylist("Songs list is null", "Relax", null, false);
            }

            private static void runDemoObjects()
            {
                // 3 valid songs
                var s1 = new Song("Violet Drive", "Kerala Dust", 2023, 5.22, Genere.Electronic);
                var s2 = new Song("Beethoven", "Thylacine", 2020, 2.57, Genere.Electronic);
                var s3 = new Song("Tel Aviv", "Little Element", 2020, 3.50, Genere.Electronic);

                // INITIALIZERS
                var studySongs = new List<Song> { s1, s2 };
                var chillSongs = new List<Song> { s3 };

                // use both Playlist ctors
                var p1 = new Playlist("Study Mix", studySongs);   // name + list
                var p2 = new Playlist("Chill Only");           // name only
                p2.AddSong(s3);

                // MusicLibrary with 2 playlists
                var lib = new MusicLibrary();
                lib.AddPlaylist(p1);
                lib.AddPlaylist(p2);

                Style.PrintGreen("=== Demo library ===");
                lib.Print();
                Console.WriteLine();
            }

            static void Main(string[] args)
            {
                Test.runSongTests();
                Test.runDemoObjects();
                AppConsole.Run();
            }
        }
    }
}
