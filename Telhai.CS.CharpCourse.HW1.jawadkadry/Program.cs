using System;
using System.Collections.Generic;

namespace Telhai.CS.CharpCourse.HW1.jawadkadry
{
    public class Program
    {
        // ספריית המוזיקה הראשית
        private static readonly MusicLibrary library = new MusicLibrary();

        // רשימת כל השירים שנוצרו (כדי שנוכל לבחור "שיר קיים")
        private static readonly List<Song> allSongs = new List<Song>();

        static void Main(string[] args)
        {
            //Console.WriteLine("Playlists at start: " + library.GetPlaylistNames().Count);

            Console.Title = "Music Library Manager";

            while (true)
            {
                PrintHeader();
                PrintMenu();

                Console.Write("Choose action (0-8): ");
                string input = Console.ReadLine();
                Console.WriteLine();

                if (input == "0")
                {
                    Console.WriteLine("Bye bye :)");
                    break;
                }

                try
                {
                    switch (input)
                    {
                        case "1":
                            CreateNewPlaylist();
                            break;

                        case "2":
                            CreateNewSong();
                            break;

                        case "3":
                            AddExistingSongToPlaylist();
                            break;

                        case "4":
                            ShowSongsInPlaylist();
                            break;

                        case "5":
                            RemoveSongFromPlaylistById();
                            break;

                        case "6":
                            ShowAllPlaylists();
                            break;

                        case "7":
                            ShowSongsInPlaylistByGenre();
                            break;

                        case "8":
                            RemovePlaylistById();
                            break;

                        default:
                            Console.WriteLine("Invalid option. Please choose 0-8.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    // כאן "תופסים" את כל החריגות מכל המחלקות
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Error: " + ex.Message);
                    Console.ResetColor();
                }

                Console.WriteLine();
                Console.WriteLine("Press ENTER to continue...");
                Console.ReadLine();
                Console.Clear();
            }
        }

        // ======== UI HELPERS ========

        private static void PrintHeader()
        {
            Console.WriteLine("=== Music Library Manager ===");
            Console.WriteLine("=== By jawad kadry (ID: 206402240) ===");
            Console.WriteLine();
        }

        private static void PrintMenu()
        {
            Console.WriteLine("1. Create new playlist");
            Console.WriteLine("2. Create new song");
            Console.WriteLine("3. Add existing song to playlist");
            Console.WriteLine("4. Show all songs in playlist");
            Console.WriteLine("5. Remove song from playlist by ID");
            Console.WriteLine("6. Show all playlists");
            Console.WriteLine("7. Show songs in playlist by genre");
            Console.WriteLine("8. Remove playlist by ID");
            Console.WriteLine("0. Exit");
            Console.WriteLine();
        }

        // ======== MENU ACTIONS ========

        // 1. יצירת פלייליסט חדש
        private static void CreateNewPlaylist()
        {
            Console.Write("Enter playlist name: ");
            string name = Console.ReadLine();

            Playlist p = new Playlist(name);
            library.AddPlaylist(p);

            Console.WriteLine($"Playlist created successfully. Id = {p.Id}");
        }

        // 2. יצירת שיר חדש
        private static void CreateNewSong()
        {
            Console.Write("Song title: ");
            string title = Console.ReadLine();

            Console.Write("Artist: ");
            string artist = Console.ReadLine();

            Console.Write("Year: ");
            int year = ReadInt();

            Console.Write("Duration in minutes (1-20): ");
            int duration = ReadInt();

            Console.WriteLine();
            Console.WriteLine("Choose genre:");
            int i = 0;
            foreach (Genre g in Enum.GetValues(typeof(Genre)))
            {
                Console.WriteLine($"{i} - {g}");
                i++;
            }

            Console.Write("Your choice: ");
            int genreIndex = ReadInt();
            Genre chosenGenre = (Genre)genreIndex;

            Song s = new Song(title, artist, year, duration, chosenGenre);
            allSongs.Add(s);

            Console.WriteLine($"Song created successfully. Id = {s.Id}");
            Console.WriteLine($"[1] {s}");
        }

        // 3. הוספת שיר קיים לפלייליסט
        private static void AddExistingSongToPlaylist()
        {
            if (allSongs.Count == 0)
            {
                Console.WriteLine("No songs in system yet. Create a song first.");
                return;
            }

            Console.Write("Enter playlist ID: ");
            int playlistId = ReadInt();

            Playlist playlist = library.GetPlaylist(playlistId);

            Console.WriteLine("Existing songs:");
            foreach (var s in allSongs)
            {
                Console.WriteLine($"[{s.Id}] {s}");
            }

            Console.Write("Enter song ID to add: ");
            int songId = ReadInt();

            Song song = allSongs.Find(s => s.Id == songId);
            if (song == null)
            {
                Console.WriteLine("Song not found.");
                return;
            }

            playlist.AddSong(song);

            Console.WriteLine("Song added successfully.");
        }

        // 4. הצגת כל השירים בפלייליסט
        private static void ShowSongsInPlaylist()
        {
            Console.Write("Enter playlist ID: ");
            int id = ReadInt();

            Playlist p = library.GetPlaylist(id);
            Console.WriteLine(p);          // ToString של הפלייליסט מדפיס גם שירים
        }

        // 5. מחיקת שיר מפלייליסט לפי ID
        private static void RemoveSongFromPlaylistById()
        {
            Console.Write("Enter playlist ID: ");
            int playlistId = ReadInt();
            Playlist p = library.GetPlaylist(playlistId);

            Console.Write("Enter song ID to remove: ");
            int songId = ReadInt();

            p.RemoveSong(songId);          // אם אין שיר – ייזרק Exception וייתפס ב-main
            Console.WriteLine("Song removed successfully.");
        }

        // 6. הצגת רשימת כל הפלייליסטים
        private static void ShowAllPlaylists()
        {
            List<string> names = library.GetPlaylistNames();

            if (names.Count == 0)
            {
                Console.WriteLine("No playlists in library.");
                return;
            }

            Console.WriteLine("Playlists:");
            foreach (var name in names)
            {
                Console.WriteLine("- " + name);
            }
        }

        // 7. הצגת כל השירים בפלייליסט לפי ז'אנר
        private static void ShowSongsInPlaylistByGenre()
        {
            Console.Write("Enter playlist ID: ");
            int playlistId = ReadInt();
            Playlist p = library.GetPlaylist(playlistId);

            Console.WriteLine("Choose genre:");
            int i = 0;
            foreach (Genre g in Enum.GetValues(typeof(Genre)))
            {
                Console.WriteLine($"{i} - {g}");
                i++;
            }

            Console.Write("Your choice: ");
            int genreIndex = ReadInt();
            Genre chosenGenre = (Genre)genreIndex;

            Console.WriteLine();
            Console.WriteLine($"Songs in playlist '{p.Name}' with genre {chosenGenre}:");

            bool any = false;
            foreach (var s in p.Songs)
            {
                if (s.Genre == chosenGenre)
                {
                    Console.WriteLine(s);
                    any = true;
                }
            }

            if (!any)
            {
                Console.WriteLine("No songs with this genre in the playlist.");
            }
        }

        // 8. מחיקת פלייליסט לפי ID
        private static void RemovePlaylistById()
        {
            Console.Write("Enter playlist ID to remove: ");
            int id = ReadInt();

            library.RemovePlaylist(id);     // אם לא קיים – Exception, נתפס ב-main
            Console.WriteLine("Playlist removed successfully.");
        }

        // ======== UTIL ========

        private static int ReadInt()
        {
            while (true)
            {
                string txt = Console.ReadLine();
                if (int.TryParse(txt, out int value))
                    return value;

                Console.Write("Invalid number, try again: ");
            }
        }
    }
}

// static void oldmain()

// }



