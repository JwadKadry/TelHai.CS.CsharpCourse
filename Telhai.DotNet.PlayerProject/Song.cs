using System;

namespace Telhai.DotNet.PlayerProject 
{
    /// <summary>
    /// Represents a song in the player.
    /// </summary>
    public class Song
    {
        public Guid Id { get; private set; }
        public string Artist { get; set; }
        public string Title { get; set; }
        public double Duration { get; set; } 

        public Song()
        {
            Id = Guid.NewGuid();
        }

        public Song(string artist, string title, double duration)
        {
            Id = Guid.NewGuid();
            Artist = artist;
            Title = title;
            Duration = duration;
        }

        public override string ToString()
        {
            int totalSeconds = (int)Math.Round(Duration * 60);
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;

            return $"{Title} - {Artist} ({minutes:D2}:{seconds:D2})";
        }
    }
}
