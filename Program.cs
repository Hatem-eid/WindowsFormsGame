using Racing.Resources;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Racing
{
    internal static class Program
    {   
        public static List<History1> historylist = new List<History1>();
        public static List<PlayerInfo> Players = new List<PlayerInfo>();
        //public static PlayerInfo playerInfo = new PlayerInfo();
        public static List<PlayerInfo> Players1 = new List<PlayerInfo>();
        public static List<string> Names = new List<string>();
        public static List<int> Ages = new List<int>();
        public static bool car1 = false, car2 = false;
        public static string Tname, Pname;
        public static int Tscore, Pscore, Duration;
        public static List<int> scores = new List<int>();
        public static string player1Name;
        public static string player2Name;
        public static List<int> durations = new List<int>();
        public static int NumOfG = 0;

        public static int collisionCount_car1;
        public static int collisionCount_car2;
        public static int gameTime;
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread] 
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            MainForm g = new MainForm();
            //Form1 form1 = new Form1();
            g.Text = "";
            g.Icon = new System.Drawing.Icon("carico.ico");
            Application.Run(g);
        }
    }
}
