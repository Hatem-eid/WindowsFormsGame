using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Racing
{
    public enum GENDER
    {
        MALE,
        FEMALE
    }
    public enum BACKGROUND_COLOR
    {
        BLUE,
        YELLOW,
        GREEN
    }
    internal class PlayerInfo
    {
       

        public string Name { get; set; }
        public int Age { get; set; }
        public GENDER Gender { get; set; }
        public BACKGROUND_COLOR BackgroundColor { get; set; }
        public string PlayerImageFileName { get; set; }
        public PlayerInfo(string Name, int Age, GENDER Gender, BACKGROUND_COLOR C, string PlayerImageFileName)
        {
            this.Name = Name;
            this.Age = Age;
            this.Gender = Gender;
            this.BackgroundColor = C;
            this.PlayerImageFileName = PlayerImageFileName;
        }
        public override string ToString()
        {
            return Name;
        }
    }
}
