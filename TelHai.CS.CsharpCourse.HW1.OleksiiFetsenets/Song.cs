

namespace TelHai.CS.CsharpCourse.HW1.OleksiiFetsenets
{

    /// <summary>
    /// Enum for all supported music genres.
    /// </summary>

    //Pop,Rock, Jazz,Classical, HipHop, Electronic, Other 
    public enum Genere
    {
        Pop = 0,
        Rock = 1,
        Jazz = 2,
        Classical = 3,
        HipHop = 4,
        Electronic = 5,
        Other = 6
    }

    /// <summary>
    /// All constant limits used for validation across the program.
    /// </summary>
    public static class Limits
    {
        public const int MinYear = 1900;
        public const int MaxYear = 2025;
        public const double MinDuration = 0.0;
        public const double MaxDuration = 20.0;
        public const int MinLengthTitle = 2;
        public const int MinLengthPlayListName = 3;
        public const int MenuMin = 0;
        public const int MenuMax = 8;

    }

    /// <summary>
    /// Simple ID generator for songs and playlists (auto-increment).
    /// </summary>
    public static class IdGenerator
    {
        private static int seed_song = 0;
        private static int seed_playlist = 0;


        public static int PlaylistSeed
        {
            get
            {
                seed_playlist++;
                return seed_playlist;
            }
        }
        public static int SongSeed
        {
            get
            {
                seed_song++;
                return seed_song;
            }
        }
    }


    /// <summary>
    /// Represents a single song object with full data validation.
    /// </summary> 

    public class Song
    {
        private int Id;
        private string Title;
        private string Artist;
        private int Year;
        private double Duration;
        private Genere Genere;


        public Song() : this("No_title", "No_artist", 2000, 1.0, Genere.Other)
        {
        }
        public Song(string title, string artist, int year, double duration, Genere genere)
        {
            if (ValidateTitleValue(title))
            {
                Title = title;
            }
            else
                throw new Exception($"Title minimum is {Limits.MinLengthTitle} and can't be null or empty");


            if (ValidateArtistValue(artist))
            {
                Artist = artist;
            }
            else
                throw new Exception($"Artist can't be null or empty");



            if (ValidateYearValue(year))
            {
                Year = year;
            }
            else
                throw new ArgumentOutOfRangeException($"Year must be between {Limits.MinYear} and {Limits.MaxYear}");


            if (ValidateDurationValue(duration))
            {
                Duration = duration;
            }
            else
                throw new ArgumentOutOfRangeException($"Duration must be between {Limits.MinDuration} and {Limits.MaxDuration}");



            if (!Enum.IsDefined(typeof(Genere), genere))
                throw new Exception("Invalid genre");
            Genere = genere;
            Id = IdGenerator.SongSeed;
        }

        private bool ValidateTitleValue(string title)
        {
            if (string.IsNullOrEmpty(title))
                return false;
            if(string.IsNullOrWhiteSpace(title))
                return false;
            if (title.Length < Limits.MinLengthTitle)
            {
                return false;
            }
            return true;
        }

        private bool ValidateArtistValue(string artist)
        {
            if (string.IsNullOrEmpty(artist))
                return false;
            return true;
        }

        private bool ValidateYearValue(int year)
        {
            if (year >= Limits.MinYear && year <= Limits.MaxYear)
            {
                return true;
            }
            return false;
        }

        private bool ValidateDurationValue(double duration)
        {
            if (duration > Limits.MinDuration && duration <= Limits.MaxDuration)
            {
                return true;
            }
            return false;
        }

        public override string ToString()
        {
            return $"id: {Id}\tTitle: {Title}\tArtist: {Artist}\tYear: {Year}\tDuration: {Duration}\tGenere: {Genere}";
        }

        public void Print()
        {
            Console.WriteLine(this);
        }

        public int getId => Id;
        public double getDuration => Duration;

        public int getYear => Year;


        public string getTitle => Title;
        public string getArtist => Artist;


        public Genere getGenere => Genere;


    }
}
