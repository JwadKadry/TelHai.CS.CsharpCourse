using System;
using System.Collections.Generic;
using System.Text;

namespace Telhai.CS.CharpCourse.HW1.jawadkadry
{
   public class MusicLibrary
    {

        public List<Playlist> playlists = new List<Playlist>();

        
        public void AddPlaylist(Playlist p)
        {
            if (p == null)
            {
                throw new ArgumentNullException(nameof(p), "Playlist is null!");
            }

           
            foreach (var pl in playlists)
            {
                if (pl.Id == p.Id)
                {
                    throw new ArgumentException(
                        $"Playlist with Id {p.Id} already exists in the library",
                        nameof(p));
                }
            }

            playlists.Add(p);
        }

        public Playlist GetPlaylist(int id)
        {
            foreach (var pl in playlists)
            {
                if (pl.Id == id)
                {
                    return pl;
                }
            }

            throw new ArgumentException(
                $"Playlist with Id {id} was not found in the library",
                nameof(id));
        }


        public void RemovePlaylist(int id)
        {
            Playlist toRemove = null;

            foreach (var pl in playlists)
            {
                if (pl.Id == id)
                {
                    toRemove = pl;
                    break;
                }
            }

            if (toRemove == null)
            {
                throw new ArgumentException(
                    $"Playlist with Id {id} was not found in the library",
                    nameof(id));
            }

            playlists.Remove(toRemove);
        }

        public List<string> GetPlaylistNames()
        {
          List<string> names = new List<string>();

            foreach (var pl in playlists)
            {
                names.Add(pl.Name);
            }

            return names;
        }










    }
}
