using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TelHai.CS.CsharpCourse.Services.Logging;


namespace TelHai.CS.CsharpCourse._03_OOP
{
    public class PlayList
    {
        private List<string> _songList;
        private string _name;
        private int count;


        private bool ValidateInput(string value) {
            return (string.IsNullOrEmpty(value));
        }

        public PlayList():this("No NAME") {
            Logger.Log("Empty Ctor", LogLevel.Debug);
            _songList = new List<string>();
            count = 0;
        }

        public PlayList(string name) { 
            Name = name; //set
        }

        public void Add_Song(string song_name)
        {
            if (ValidateInput(song_name))
            {
                return;
                
            }
            _songList.Add(song_name);
            count = _songList.Count;
            ;
        }

        public bool Remove_Song(string song_name)
        {
            if (ValidateInput(song_name))
            {
                return false;

            }
            _songList.Remove(song_name);
            count = _songList.Count;
            return true;
            ;
        }





        public string Name {
            get => _name;
            set
            {
                if (ValidateInput(value))
                {
                    _name = "<NO PLAYLIST NAME>";
                }
                _name = value;
            }

        }

        public int Count {
            get { return _songList.Count; }
        }


//Automatic Property;

        public int Id { get; set; }




    }
}
