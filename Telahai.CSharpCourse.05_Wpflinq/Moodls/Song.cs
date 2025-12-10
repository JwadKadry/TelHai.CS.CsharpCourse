using System;

namespace Telahai.CSharpCourse._05_Wpflinq.Moodls
{
    internal class Song
    {
        // מזהה השיר – נשמר כמחרוזת, אבל נוצר מ-GUID
        public string Id { get; set; }

        // שם השיר (כמו שהיה בקוד המקורי)
        public string Name { get; set; }

        // משך השיר בדקות
        public float Duration { get; set; }

        public Song()
        {
            // GUID חדש בתור מחרוזת – גם עומד בדרישה של GUID,
            // וגם שומר את הטייפ string כדי שהקוד הקיים לא יישבר
            Id = Guid.NewGuid().ToString();
            Name = string.Empty;
            Duration = 0f;
        }

        public Song(string name, float duration) : this()
        {
            Name = name;
            Duration = duration;
        }

        public override string ToString()
        {
            return $"{Name} | {Duration}";
        }

    }
}
