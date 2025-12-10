using System;
using System.Collections.Generic;
using System.Text;

namespace Telhai.CS.CharpCourse.HW1.jawadkadry
{
    public class Playlist
    {
        private static int nextId = 1;
        
        private string name = "";
        private List<Song> songs = new List<Song>();


        public int Id { get; private set; }
        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentNullException("name is Empty or null!");
                }
                if (value.Length < 3)
                {
                    throw new ArgumentException("name length is less than 2 characters!");
                }
                name = value;
            }

        }

        /// <summary>
        /// 
        /// </summary>
        public List<Song> Songs
        {
            get => songs;
            private set => songs = value ?? new List<Song>();  
        }



        public Playlist() 
        {
            Id = nextId++;
            songs = new List<Song>();

        }
        public Playlist(string name): this()
        {
            Name = name;

        }

        public Playlist(string name,List<Song>songs):this(name)
        {

            Songs = songs;

        }


        public override string ToString()
        {
           
            StringBuilder sb = new StringBuilder();

        
            sb.AppendLine($"Id: {Id}");
            sb.AppendLine($"Name: {Name}");
            sb.AppendLine($"Songs count: {Songs.Count}");

            sb.AppendLine("Songs:");

         
            for (int i = 0; i < Songs.Count; i++)
            {
                Song s = Songs[i];
             
                sb.AppendLine($"  [{i + 1}] {s}");
            }

            if (Songs.Count == 0)
            {
                sb.AppendLine("  (no songs in playlist)");
            }

            return sb.ToString();
        }

        public void Print()
        {
            Console.WriteLine(ToString());
        }


        public void AddSong(Song song)
        {
            if (song == null)
            {
                throw new ArgumentNullException("song is null!");
            }
            Songs.Add(song);
        }

        public void RemoveSong(int songId)
        {
            
            Song songToRemove = FindSong(songId);
            if (songToRemove == null)
            { 
                throw new ArgumentException($"No song found with Id {songId}.");
            }
            Songs.Remove(songToRemove);
        }

        public Song FindSong(int songId)
        {
            foreach (var s in songs)
            {
                if (s.Id == songId)
                {
                    return s;
                }
            }

            return null;
        }

        public double GetTotalDuration()
        {
            double totalDuration = 0;
            foreach (var s in Songs)
            {
                totalDuration += s.duration;
            }
            return totalDuration;
        }


    }
}
