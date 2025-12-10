using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Telahai.CSharpCourse._05_Wpflinq.Moodls;

namespace Telahai.CSharpCourse._05_Wpflinq
{
    /// <summary>
    /// Main window for WPF + LINQ over Song list.
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Song> _songs = new List<Song>();

        public MainWindow()
        {
            InitializeComponent();
        }

        // רענון הרשימה בליסטבוקס
        private void RefreshList(IEnumerable<Song>? songs = null)
        {
            if (songs == null)
                songs = _songs;

            lstSongs.ItemsSource = null;
            lstSongs.ItemsSource = songs.ToList();
        }

        // טעינת שירים לדוגמה
        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            _songs = new List<Song>
            {
                new Song("Summer Night", 3.5f),
                new Song("Lonely Road", 4.2f),
                new Song("Dreams", 2.8f),
                new Song("Silent Rain", 5.1f),
                new Song("Happy Day", 2.5f),
                new Song("Golden Sky", 3.0f),
                new Song("TelHai Groove", 6.3f),
                new Song("Last Train", 4.0f)
            };

            RefreshList();
        }

        // הוספת שיר מהטקסטבוקסים
        private void btnAddSong_Click(object sender, RoutedEventArgs e)
        {
            string id = txtId.Text.Trim();
            string name = txtName.Text.Trim();
            string durationText = txtDuration.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(durationText))
            {
                MessageBox.Show("Name and Duration are required.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!float.TryParse(durationText, out float duration))
            {
                MessageBox.Show("Duration must be a number (for example 3.5).", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // אם לא הוכנס Id – נייצר GUID לבד
            if (string.IsNullOrWhiteSpace(id))
            {
                id = Guid.NewGuid().ToString();
            }

            Song s = new Song(name, duration)
            {
                Id = id
            };

            _songs.Add(s);
            RefreshList();

            txtId.Clear();
            txtName.Clear();
            txtDuration.Clear();
        }

        // חיפוש לפי Name או Id
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            string query = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(query))
            {
                RefreshList();
                return;
            }

            var result = _songs.Where(s =>
                (!string.IsNullOrEmpty(s.Name) &&
                    s.Name.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(s.Id) &&
                    s.Id.Contains(query, StringComparison.OrdinalIgnoreCase)));

            RefreshList(result);
        }

        // מיון לפי Name
        private void btnSortByName_Click(object sender, RoutedEventArgs e)
        {
            var sorted = _songs
                .OrderBy(s => s.Name)
                .ToList();

            RefreshList(sorted);
        }

        // מיון לפי משך
        private void btnSortByDuration_Click(object sender, RoutedEventArgs e)
        {
            var sorted = _songs
                .OrderBy(s => s.Duration)
                .ToList();

            RefreshList(sorted);
        }

        // שירים קצרים (≤ 3.0 דקות)
        private void btnShortSongs_Click(object sender, RoutedEventArgs e)
        {
            var shortOnes = _songs
                .Where(s => s.Duration <= 3.0f)
                .ToList();

            RefreshList(shortOnes);
        }

        // סכום משך כל השירים
        private void btnTotalDuration_Click(object sender, RoutedEventArgs e)
        {
            if (_songs.Count == 0)
            {
                MessageBox.Show("No songs loaded.");
                return;
            }

            float total = _songs.Sum(s => s.Duration);
            MessageBox.Show($"Total duration: {total:F1} minutes", "Total Duration");
        }

        // השיר הארוך ביותר
        private void btnLongestSong_Click(object sender, RoutedEventArgs e)
        {
            if (_songs.Count == 0)
            {
                MessageBox.Show("No songs loaded.");
                return;
            }

            var longest = _songs
                .OrderByDescending(s => s.Duration)
                .First();

            MessageBox.Show($"Longest song:\n{longest}", "Longest Song");
        }
    }
}
