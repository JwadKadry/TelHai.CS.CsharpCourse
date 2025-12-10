

namespace TelHai.CS.CsharpCourse.HW1.OleksiiFetsenets
{

    /// <summary>
    /// Represents a collection of playlists (main storage / root container).
    /// </summary>


    public class MusicLibrary
    {
        public List<Playlist> playlists { get; }

        public MusicLibrary()
        {
            playlists = new List<Playlist>();
        }

        public void AddPlaylist(Playlist p)
        {
            playlists.Add(p);
        }
        public Playlist GetPlaylist(int id)
        {
            foreach (Playlist p in playlists)
            {
                if (id == p.getId)
                {
                    return p;
                }
            }
            throw new Exception("Playlist not found");
        }
        public void RemovePlaylist(int id)
        {
            Playlist toRemove = GetPlaylist(id);
            if (toRemove != null)
            {
                playlists.Remove(toRemove);
            }
        }
        public List<string> GetPlaylistNames()
        {
            List<string> names = new List<string>();
            foreach (Playlist p in playlists)
            {
                names.Add(p.getName);
            }
            return names;
        }

        public void Print()
        {
            if (playlists.Count == 0) {
                throw new Exception("Music Library is empty");
            }
            foreach (Playlist p in playlists)
            {
                Console.WriteLine($"ID: {p.getId}  |  Name: {p.getName}");
            }
        }
    }
}
