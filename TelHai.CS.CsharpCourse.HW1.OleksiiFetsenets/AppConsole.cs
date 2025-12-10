

namespace TelHai.CS.CsharpCourse.HW1.OleksiiFetsenets
{
    /// <summary>
    /// Simple console UI for working with the MusicLibrary (menu + actions).
    /// </summary>
    static public class AppConsole
    {
        static private MusicLibrary musicLibrary = new();
        static private Playlist created_songs = new();

        /// <summary>
        /// Main loop: init memory playlist and show menu until user exits.
        /// </summary>
        static public void Run()
        {
            musicLibrary = new MusicLibrary();
            created_songs = new Playlist("Memory");
            Console.WriteLine("=== Music Library System Menu ===");
            while (true)
            {
                Menu();
                int choice;
                while (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.Write("Invalid input. Enter a number: ");
                }
                if (!ValidateChoice(choice))
                {
                    Console.WriteLine("Choose a number from the menu!");
                    continue;
                }
                switch (choice)
                {
                    case 1:
                        CreatePlaylist();
                        break;
                    case 2:
                        CreateSong();
                        break;
                    case 3:
                        AddExistingSong();
                        break;
                    case 4:
                        ShowAllSongsInPlaylist();
                        break;
                    case 5:
                        DeleteSongById();
                        break;
                    case 6:
                        ShowAllPlaylists();
                        break;
                    case 7:
                        ShowAllSongsByGenere();
                        break;
                    case 8:
                        DeletePlaylisyById();
                        break;
                    case 0:
                        Console.WriteLine("Goodbye!");
                        return;
                }
                Console.WriteLine();

            }
        }

        /// <summary>
        /// Read an integer id from user (with basic validation).
        /// </summary>
        static private int idInput(string value)
        {
            Console.Write($"Enter {value} id: ");
            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Style.PrintRed("Invalid input. Enter a number: ");
            }
            return id;
        }

        /// <summary>
        /// Get playlist by id from library or throw if not found.
        /// </summary>
        static private Playlist bringPlaylistFromMusicLib(int id)
        {
            Playlist p_list = musicLibrary.GetPlaylist(id);
            if (p_list == null)
            {
                throw new Exception("Playlist not found");
            }
            return p_list;
        }

        /// <summary>
        /// Get song by id from the temporary "Memory" playlist or throw if not found.
        /// </summary>
        static private Song bringSongFromCreatedSongs(int song_id)
        {
            Song s = created_songs.FindSong(song_id);
            if (s == null)
            {
                throw new Exception($"Song not found");
            }
            return s;
        }

        /// <summary>
        /// Ask user for playlist id and print all songs in that playlist.
        /// </summary>
        static private void ShowAllSongsInPlaylist()
        {
            try
            {
                musicLibrary.Print();
                int id = idInput("playlist");
                Playlist p_list = bringPlaylistFromMusicLib(id);
                p_list.Print();
            }
            catch (Exception e)
            {

                Style.PrintRed(e.Message);
            }
        }

        /// <summary>
        /// Delete one song from a playlist by song id (with feedback).
        /// </summary>
        static private void DeleteSongById()
        {
            try
            {
                musicLibrary.Print();
                int id = idInput("playlist");
                Playlist p_list = bringPlaylistFromMusicLib(id);
                p_list.Print();
                int song_id = idInput("song");
                Song temp_song = p_list.FindSong(song_id);
                if (temp_song == null)
                {
                    throw new Exception("Song doesn't exist in the playlist");
                }
                p_list.RemoveSong(song_id);
                Style.PrintGreenFlat("Success:");
                Console.WriteLine($"{temp_song.getTitle} deleted");
            }
            catch (Exception e)
            {

                Style.PrintRed(e.Message);
            }

        }
        static private void ShowAllPlaylists()
        {
            try
            {
                musicLibrary.Print();
            }
            catch (Exception e)
            {

                Style.PrintRed(e.Message);
            }
        }
        static private void ShowAllSongsByGenere()
        {
            try
            {
                musicLibrary.Print();
                int id = idInput("playlist");
                Playlist p_list = bringPlaylistFromMusicLib(id);
                Console.Write($"Enter genere of the song: (Pop, Rock, Jazz,Classical, HipHop, Electronic, Other)");
                Genere genere;
                while (!Enum.TryParse(Console.ReadLine(), out genere))
                {
                    Style.PrintRed("Invalid input. Enter a genere ");
                }
                p_list.PrintByGenere(genere);

            }
            catch (Exception e)
            {
                Style.PrintRed(e.Message);
            }

        }
        static private void DeletePlaylisyById()
        {
            try
            {
                musicLibrary.Print();
                int id = idInput("playlist");
                Playlist p_list = bringPlaylistFromMusicLib(id);
                musicLibrary.RemovePlaylist(id);
            }
            catch (Exception e)
            {
                Style.PrintRed(e.Message);
            }
        }



        static private void AddExistingSong()
        {
            try
            {
                musicLibrary.Print();
                int id = idInput("playlist");
                Playlist p_list = bringPlaylistFromMusicLib(id);
                Style.PrintGreen("Songs in Memory");
                created_songs.Print();
                int song_id = idInput("song");
                Song s = bringSongFromCreatedSongs(song_id);
                p_list.AddSong(s);
                created_songs.RemoveSong(song_id);
                Console.WriteLine("Song was added successfully.");

            }
            catch (Exception e)
            {
                Style.PrintRed(e.Message);
            }

        }

        static private void CreatePlaylist()
        {
            Console.Write("Enter Playlist name: ");
            string? input = Console.ReadLine();
            try
            {
                Playlist p = new Playlist(input!);
                musicLibrary.AddPlaylist(p);
                Style.PrintGreen("Playlist was created.");

            }
            catch (Exception e)
            {
                Style.PrintRed(e.Message);
                Style.PrintRed("Playlist was not created.");
            }
        }


        //(string title, string artist, int year, double duration, Genere genere)
        static private void CreateSong()
        {
            Console.Write("Enter Title: ");
            string? title = Console.ReadLine();

            Console.Write("Enter Artist: ");
            string? artist = Console.ReadLine();

            Console.Write("Enter Year: ");
            int year;
            while (!int.TryParse(Console.ReadLine(), out year))
            {
                Style.PrintRed("Invalid input. Enter a number: ");
            }
            Console.Write("Enter duration of the song: ");
            double duration;
            while (!double.TryParse(Console.ReadLine(), out duration))
            {
                Style.PrintRed("Invalid input. Enter a number: ");
            }
            Console.Write($"Enter genere of the song: (Pop, Rock, Jazz,Classical, HipHop, Electronic, Other) ");
            Genere genere;
            while (!Enum.TryParse(Console.ReadLine(), out genere))
            {
                Style.PrintRed("Invalid input. Enter a genere ");
            }
            try
            {
                Song s = new Song(title!, artist!, year, duration, genere);
                created_songs.AddSong(s);
                Style.PrintGreen("Song was created.");
            }
            catch (Exception e)
            {
                Style.PrintRed(e.Message);
                Style.PrintRed("Song was not created.");
            }
        }

        static private bool ValidateChoice(int choice)
        {
            if (choice >= Limits.MenuMin && choice <= Limits.MenuMax)
            {
                return true;
            }
            return false;
        }

        static private void Menu()
        {
            Console.WriteLine("1. Create a new playlist");
            Console.WriteLine("2. Create a new song");
            Console.WriteLine("3. Add an existing song to a playlist");
            Console.WriteLine("4. Display all songs in a playlist");
            Console.WriteLine("5. Delete a song from a playlist by ID");
            Console.WriteLine("6. Display all playlists");
            Console.WriteLine("7. Display all songs in the library by genre");
            Console.WriteLine("8. Delete a playlist by ID");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an action: ");
        }
    }
}
