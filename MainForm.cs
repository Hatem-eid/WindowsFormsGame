using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Racing
{
    

    public partial class MainForm : Form
    {

        public MainForm()
        {
            InitializeComponent();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void currentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Profile profile = new Profile("New Profile", true);
            profile.Icon = new System.Drawing.Icon("carico.ico");
            profile.ShowDialog();
        }

        private void endToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Program.Players.Count <= 0)
                MessageBox.Show("Please create new profile");
            else if (Program.Players.Count == 1)
                MessageBox.Show("Please create another profile");
            else
            {
                newGame newGame = new newGame();
                newGame.Icon = new System.Drawing.Icon("carico.ico");
                newGame.Show();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
         
        }

        private void endGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            

        }

        private void newToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Profile profileForm = new Profile("Current Profile", false);
            profileForm.ShowDialog();

        }

        private void historyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            History history = new History();
            history.Icon = new System.Drawing.Icon("carico.ico");
            history.ShowDialog();
        }

        private void statisticsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Statistics s = new Statistics();
            s.Icon = new System.Drawing.Icon("carico.ico");
            s.ShowDialog();
        }
    }
}
