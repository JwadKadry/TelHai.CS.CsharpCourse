using System.Text;



namespace TelHai.CS.CsharpCourse.HW1.OleksiiFetsenets
{

    /// <summary>
    /// Represents a playlist that holds multiple songs.
    /// </summary>

    public class Playlist
    {
        private int Id;
        private string Name;
        private List<Song> Songs;

        /// <summary>
        /// C'tor for default auto-named playlist.
        /// </summary>
        public Playlist() : this("New Playlist")
        {
        }

        /// <summary>
        /// C'tor for playlist with only name (validated).
        /// </summary>

        public Playlist(string name)
        {
            if (ValidateNameValue(name))
            {
                Name = name;
            }
            else
                throw new Exception("Playlist name must be at least 3 characters and not empty");
            Songs = new List<Song>();
            Id = IdGenerator.PlaylistSeed;
        }

        /// <summary>
        /// C'tor for playlist with name and existing song list.
        /// </summary>

        public Playlist(string name, List<Song> songs) : this(name)
        {
            if (songs != null) { Songs = songs; }
            else
                throw new Exception("Songs passed to c'tor can't be null");

        }



        private bool ValidateNameValue(string name)
        {
            if (string.IsNullOrEmpty(name))
                return false;
            if (string.IsNullOrWhiteSpace(name))
                return false;
            if (name.Length < Limits.MinLengthPlayListName)
            {
                return false;
            }
            return true;
        }


        public void AddSong(Song s)
        {
            Songs.Add(s);
        }

        public void RemoveSong(int songId)
        {
            Song toRemove = FindSong(songId);
            if (toRemove != null)
            {
                Songs.Remove(toRemove);
            }
        }

        public Song FindSong(int songId)
        {
            foreach (Song s in Songs)
            {
                if (s.getId == songId)
                {
                    return s;
                }
            }
            throw new Exception("Song not found");
        }

        public double GetTotalDuration()
        {
            double total_duration = 0;
            foreach (Song s in Songs)
            {
                total_duration += s.getDuration;
            }
            return total_duration;
        }

        public void Print()
        {
            if (Songs.Count == 0)
            {
                throw new Exception("Playlist is empty");

            }
            else

                Console.WriteLine(this);
        }

        public void PrintByGenere(Genere genere)
        {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (Song s in Songs)
            {
                if (s.getGenere == genere)
                {
                    stringBuilder.AppendLine(s.ToString());
                }
            }
            Console.WriteLine(stringBuilder.ToString());
        }

        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine($"id: {Id}\tPlaylist: {Name}");
            foreach (Song s in Songs)
            {
                stringBuilder.AppendLine(s.ToString());
            }
            return stringBuilder.ToString();
        }

        public int getId => Id;
        public string getName => Name;
    }
}
