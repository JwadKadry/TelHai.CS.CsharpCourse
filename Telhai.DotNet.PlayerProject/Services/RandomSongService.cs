using System;
using System.Collections.Generic;
using System.Linq;

namespace Telhai.DotNet.PlayerProject.Services
{
    /// <summary>
    /// Random song generator service (Singleton).
    /// </summary>
    public class RandomSongService : ISongService
    {
        // Singleton instance
        private static readonly RandomSongService _instance = new RandomSongService();
        public static RandomSongService Instance => _instance;

        private readonly Random _random = new Random();

        // "בנק" קטן של אמנים ושמות שירים
        private readonly string[] _artists =
        {
            "Arik Einstein", "Shlomo Artzi", "Adele", "Coldplay",
            "Eyal Golan", "Metallica", "Beyoncé", "Ed Sheeran"
        };

        private readonly string[] _titles =
        {
            "Dreams", "Summer Night", "TelHai Groove", "Lonely Road",
            "Happy Day", "Silent Rain", "Golden Sky", "Midnight Dance"
        };

        // ctor פרטי – כדי לא לאפשר new מבחוץ
        private RandomSongService()
        {
        }

        public List<Song> GenerateSongs(int count)
        {
            var songs = new List<Song>();

            for (int i = 0; i < count; i++)
            {
                string artist = _artists[_random.Next(_artists.Length)];
                string title = _titles[_random.Next(_titles.Length)];

                // Duration אקראי בין 1.0 ל־10.0 דקות עם ספרה אחת אחרי הנקודה
                double duration = Math.Round(1.0 + _random.NextDouble() * 9.0, 1);

                songs.Add(new Song(artist, title, duration));
            }

            return songs;
        }
    }
}
