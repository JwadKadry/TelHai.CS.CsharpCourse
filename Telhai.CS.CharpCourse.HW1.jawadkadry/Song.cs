using System;
using System.Collections.Generic;
using System.Text;

namespace Telhai.CS.CharpCourse.HW1.jawadkadry
{
    public class Song
    {


        private static int nextId = 1;
        private string Title = "";
        private string Artist = "";
        private int Year;
        private int Duration;
        Genre genre;


        public int Id { get; private set; }

        public string title
        {
            get => Title;

            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentNullException("title is Empty or null!");
                }
                if (value.Length < 2)
                {
                    throw new ArgumentException("title length is less than 2 characters!");
                }
                Title = value;
            }
        }

        public string artist
        {
            get => Artist;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentNullException("artist is Empty or null!");
                }
                Artist = value;
            }

        }

        public int year
        {
            get => Year;
            set
            {
                if (value < 1900 || value > 2025)
                {
                    throw new ArgumentOutOfRangeException($"year must be between 1900 and 2025 !");
                }
                Year = value;
            }
        }

        public int duration
        {
            get => Duration;
            set
            {
                if (value < 1 || value > 20)
                {
                    throw new ArgumentOutOfRangeException("duration must be between 1-20!");
                }
                Duration = value;
            }
        }



        public Genre Genre
        {
            get => genre;

            set
            {
                if (!Enum.IsDefined(typeof(Genre), value))
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(genre),
                        value,
                        "the value is not from Genre");
                }
                genre = value;

            }

        }



        public Song() //: this("Empty", "Unknown Artist", 2000, 3, Genre.Other)
        {

        }
        public Song(string title, string artist, int year, int duration, Genre genre)
        {
            this.Id = nextId++;
            this.title = title;
            this.artist = artist;
            this.year = year;
            this.duration = duration;
            this.Genre = genre;
        }

        
        public override string ToString()
        {
            return $"Id: {Id}, Title: {title}, Artist: {artist}, Year: {year}, Duration: {duration} min, Genre: {Genre}";
        }

        public void Print()
        {
            Console.WriteLine(ToString());
        }

    }
}
