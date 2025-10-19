using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Racing.Resources
{
    public partial class Form1 : Form
    {


        public Form1()
        {
            InitializeComponent();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
                GamePlay.l++;
                GamePlay l2 = new GamePlay();
                l2.Show();
                this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            History1 His = new History1();

            His.Date = DateTime.Now.ToShortDateString();
            His.Duration_s = Program.gameTime;
            His.car1 = Program.player1Name;
            His.car1Score = Program.collisionCount_car1;
            His.car2 = Program.player2Name;
            His.car2Score = Program.collisionCount_car2;
            Program.historylist.Add(His);

            Program.scores.Add(Program.collisionCount_car1);
            Program.scores.Add(Program.collisionCount_car2);
            Program.durations.Add(Program.gameTime);

            this.Hide();
            MainForm mainForm = new MainForm();
            mainForm.Show();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
