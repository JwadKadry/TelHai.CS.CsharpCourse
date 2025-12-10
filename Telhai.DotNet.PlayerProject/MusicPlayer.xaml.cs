using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Telhai.DotNet.PlayerProject;
using Telhai.DotNet.PlayerProject.Services;

namespace Telhai.DotNet.PlayerProject
{
    /// <summary>
    /// Interaction logic for MusicPlayer.xaml
    /// </summary>
    public partial class MusicPlayer : Window
    {
        // ===== נגן MP3 מהכיתה =====
        private MediaPlayer mediaPlayer = new MediaPlayer();
        private DispatcherTimer timer = new DispatcherTimer();
        private List<MusicTrack> library = new List<MusicTrack>(); // קבצי MP3 אמיתיים
        private bool isDragging = false;
        private const string FILE_NAME = "library.json";

        // ===== רשימת שירים לוגית למטלה (Song + LINQ) =====
        private List<Song> _songs = new List<Song>();

        public MusicPlayer()
        {
            InitializeComponent();

            timer.Interval = TimeSpan.FromMilliseconds(500);
            timer.Tick += Timer_Tick;

            this.Loaded += MusicPlayer_Loaded;
        }

        private void MusicPlayer_Loaded(object sender, RoutedEventArgs e)
        {
            LoadLibrary();
            txtStatus.Text = "Ready";
        }

        // --------------------------------------------------------------------
        //                           PLAYER CONTROLS
        // --------------------------------------------------------------------

        private void BtnPlay_Click(object sender, RoutedEventArgs e)
        {
            mediaPlayer.Play();
            timer.Start();
            txtStatus.Text = "Playing";
        }

        private void BtnPause_Click(object sender, RoutedEventArgs e)
        {
            mediaPlayer.Pause();
            txtStatus.Text = "Paused";
        }

        private void BtnStop_Click(object sender, RoutedEventArgs e)
        {
            mediaPlayer.Stop();
            timer.Stop();
            sliderProgress.Value = 0;
            txtStatus.Text = "Stopped";
        }

        private void SliderVolume_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            mediaPlayer.Volume = sliderVolume.Value;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            // עדכון פרוגרס רק אם יש שיר ושהמשתמש לא גורר
            if (mediaPlayer.Source != null &&
                mediaPlayer.NaturalDuration.HasTimeSpan &&
                !isDragging)
            {
                sliderProgress.Maximum = mediaPlayer.NaturalDuration.TimeSpan.TotalSeconds;
                sliderProgress.Value = mediaPlayer.Position.TotalSeconds;
            }
        }

        private void Slider_DragStarted(object sender, MouseButtonEventArgs e)
        {
            isDragging = true; // עוצרים עדכוני טיימר בזמן גרירה
        }

        private void Slider_DragCompleted(object sender, MouseButtonEventArgs e)
        {
            isDragging = false; // חוזרים לעדכן מהטיימר
            mediaPlayer.Position = TimeSpan.FromSeconds(sliderProgress.Value);
        }

        // --------------------------------------------------------------------
        //                       MP3 LIBRARY (MusicTrack)
        // --------------------------------------------------------------------

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            // בחירת קבצי MP3 מהמחשב
            OpenFileDialog ofd = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "MP3 Files|*.mp3"
            };

            if (ofd.ShowDialog() == true)
            {
                foreach (string file in ofd.FileNames)
                {
                    MusicTrack track = new MusicTrack
                    {
                        Title = System.IO.Path.GetFileNameWithoutExtension(file),
                        FilePath = file
                    };
                    library.Add(track);
                }

                UpdateLibraryUI();
                SaveLibrary();
            }
        }

        private void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            if (lstLibrary.SelectedItem is MusicTrack track)
            {
                library.Remove(track);
                UpdateLibraryUI();
                SaveLibrary();
            }
        }

        private void LstLibrary_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // פועל רק אם הפריט הוא MusicTrack (לא Song)
            if (lstLibrary.SelectedItem is MusicTrack track)
            {
                mediaPlayer.Open(new Uri(track.FilePath));
                mediaPlayer.Play();
                timer.Start();
                txtCurrentSong.Text = track.Title;
                txtStatus.Text = "Playing";
            }
        }

        private void SaveLibrary()
        {
            string json = JsonSerializer.Serialize(library);
            File.WriteAllText(FILE_NAME, json);
        }

        private void LoadLibrary()
        {
            if (File.Exists(FILE_NAME))
            {
                string json = File.ReadAllText(FILE_NAME);
                library = JsonSerializer.Deserialize<List<MusicTrack>>(json) ?? new List<MusicTrack>();
                UpdateLibraryUI();
            }
        }

        // רענון ה-ListBox לפי ספריית MusicTrack (MP3 אמיתיים)
        private void UpdateLibraryUI()
        {
            lstLibrary.ItemsSource = null;
            lstLibrary.ItemsSource = library;
        }

        // --------------------------------------------------------------------
        //                       SONG LIST (Song + LINQ)
        // --------------------------------------------------------------------

        // רענון ה-ListBox לפי רשימת Song (למטלת LINQ)
        private void RefreshLibrary(IEnumerable<Song> songs = null)
        {
            if (songs == null)
                songs = _songs;

            lstLibrary.ItemsSource = null;
            lstLibrary.ItemsSource = songs.ToList();
        }

        // Load 50 Songs – מהשירות הרנדומלי
        private void btnLoad50_Click(object sender, RoutedEventArgs e)
        {
            _songs = RandomSongService.Instance.GenerateSongs(50);
            RefreshLibrary();
        }

        // Add Song – לפי Artist / Title / Duration
        private void btnAddSong_Click(object sender, RoutedEventArgs e)
        {
            string artist = txtArtist.Text.Trim();
            string title = txtTitle.Text.Trim();
            string durationText = txtDuration.Text.Trim();

            // 1. כל השדות חייבים להיות מלאים
            if (string.IsNullOrWhiteSpace(artist) ||
                string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(durationText))
            {
                MessageBox.Show("All fields must be filled.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // 2. Duration מספר
            if (!double.TryParse(durationText, out double duration))
            {
                MessageBox.Show("Duration must be a number (for example 3.5).", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // 3. Duration בטווח 1–10
            if (duration < 1.0 || duration > 10.0)
            {
                MessageBox.Show("Duration must be between 1 and 10 minutes.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // 4. יצירת השיר והוספה לרשימה
            var song = new Song(artist, title, duration);
            _songs.Add(song);
            RefreshLibrary();

            // 5. ניקוי שדות
            txtArtist.Clear();
            txtTitle.Clear();
            txtDuration.Clear();
        }

        // Search לפי Artist/Title (לא רגיש ל-Case)
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            string query = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(query))
            {
                // ריק → חזרה לרשימה מלאה
                RefreshLibrary();
                return;
            }

            var result = _songs.Where(s =>
                s.Artist.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                s.Title.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();

            RefreshLibrary(result);
        }

        // Sort1 – מיון לפי משך
        private void btnSort1_Click(object sender, RoutedEventArgs e)
        {
            var sorted = _songs
                .OrderBy(s => s.Duration)
                .ToList();

            RefreshLibrary(sorted);
        }

        // Sort2 – מיון לפי Artist ואז Title
        private void btnSort2_Click(object sender, RoutedEventArgs e)
        {
            var sorted = _songs
                .OrderBy(s => s.Artist)
                .ThenBy(s => s.Title)
                .ToList();

            RefreshLibrary(sorted);
        }

        // Short Hits – שירים קצרים (<= 3.0 דקות)
        private void btnShortHits_Click(object sender, RoutedEventArgs e)
        {
            var shortHits = _songs
                .Where(s => s.Duration <= 3.0)
                .ToList();

            RefreshLibrary(shortHits);
        }

        // Total Duration – סכום הזמנים
        private void btnTotalDuration_Click(object sender, RoutedEventArgs e)
        {
            if (_songs.Count == 0)
            {
                MessageBox.Show("No songs loaded.");
                return;
            }

            double total = _songs.Sum(s => s.Duration);
            MessageBox.Show($"Total duration: {total:F1} minutes", "Total Duration");
        }

        // Average Length – ממוצע
        private void btnAverageLength_Click(object sender, RoutedEventArgs e)
        {
            if (_songs.Count == 0)
            {
                MessageBox.Show("No songs loaded.");
                return;
            }

            double avg = _songs.Average(s => s.Duration);
            MessageBox.Show($"Average song length: {avg:F1} minutes", "Average Length");
        }

        // Longest Song – הארוך ביותר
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

        // GroupBy Artist – לפי המטלה: תצוגה ב-MessageBox
        private void btnGroupByArtist_Click(object sender, RoutedEventArgs e)
        {
            if (_songs.Count == 0)
            {
                MessageBox.Show("No songs loaded.");
                return;
            }

            var groups = _songs
                .GroupBy(s => s.Artist)
                .Select(g => $"{g.Key}: {g.Count()} songs");

            string message = string.Join(Environment.NewLine, groups);
            MessageBox.Show(message, "Songs by Artist");
        }
    }
}
