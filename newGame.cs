using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Racing
{



    public partial class newGame : Form
    {


        public newGame()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (checkBox1.Checked == true && checkBox2.Checked == false)
                computer = 1;
            else if (checkBox1.Checked == true && checkBox2.Checked == false)
                computer = 2;
            else if (checkBox1.Checked == true && checkBox2.Checked == true)
                computer = 3;
            else computer = 0;


            if (checkBox1.Checked == true && checkBox2.Checked == false)
            {
                if (comboBox2.SelectedItem != null)
                {

                    Program.NumOfG++;
                    Program.Duration = 0;
                    Program.Pscore = 0;
                    Program.Tscore = 0;


                    Program.Tname = "Computer1";
                    Program.Pname = comboBox2.SelectedItem.ToString();

                    Program.player1Name = comboBox1.SelectedItem.ToString();
                    Program.player2Name = comboBox2.SelectedItem.ToString();
                    Program.gameTime = 0;
                    Program.collisionCount_car1 = 0;
                    Program.collisionCount_car2 = 0;

                    GamePlay gameForm = new GamePlay();
                   
                    gameForm.Show();
                    this.Visible = false;
                }
                else MessageBox.Show("Please Choose your profile correctly");
            }
            else if (checkBox1.Checked == false && checkBox2.Checked == true)
            {
                if (comboBox1.SelectedItem != null)
                {

                    Program.NumOfG++;
                    Program.Duration = 0;
                    Program.Pscore = 0;
                    Program.Tscore = 0;

                    Program.Pname = "Computer2";
                    Program.Tname = comboBox1.SelectedItem.ToString();

                    Program.player1Name = comboBox1.SelectedItem.ToString();
                    Program.player2Name = comboBox2.SelectedItem.ToString();
                    Program.gameTime = 0;
                    Program.collisionCount_car1 = 0;
                    Program.collisionCount_car2 = 0;

                    GamePlay gameForm = new GamePlay();
                 
                    gameForm.Show();
                    this.Visible = false;
                }
                else MessageBox.Show("Please Choose your profile correctly");
            }
            else if (checkBox1.Checked == true && checkBox2.Checked == true)
            {

                    Program.NumOfG++;
                    Program.Duration = 0;
                    Program.Pscore = 0;
                    Program.Tscore = 0;

                    Program.Pname = "Computer2";
                    Program.Tname = "Computer1";

                    Program.player1Name = comboBox1.SelectedItem.ToString();
                    Program.player2Name = comboBox2.SelectedItem.ToString();
                Program.gameTime = 0;
                Program.collisionCount_car1 = 0;
                Program.collisionCount_car2 = 0;




                GamePlay gameForm = new GamePlay();
                   
                    gameForm.Show();
                    this.Visible = false;
               
            }
            else if (comboBox1.SelectedItem == comboBox2.SelectedItem
                  || comboBox1.SelectedItem == null || comboBox2.SelectedItem == null)
                MessageBox.Show("Please Choose your profile correctly");
            else
            {

                Program.NumOfG++;
                Program.Duration = 0;
                Program.Pscore = 0;
                Program.Tscore = 0;


                Program.Tname = comboBox1.SelectedItem.ToString();
                Program.Pname = comboBox2.SelectedItem.ToString();

                Program.player1Name = comboBox1.SelectedItem.ToString();
                Program.player2Name = comboBox2.SelectedItem.ToString();
                Program.gameTime = 0;
                Program.collisionCount_car1 = 0;
                Program.collisionCount_car2 = 0;

                GamePlay gameForm = new GamePlay();
                gameForm.Show();
                this.Visible = false;
            }
        }


    
        
        private void newGame_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = Program.Players;
            comboBox2.DataSource = Program.Players1;
            comboBox1.SelectedItem = null;
            comboBox2.SelectedItem = null;

           

        }
        
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (comboBox1.SelectedIndex == 0)
            { 
                Profile.btn1 = true;
                Profile.btn2 = false;
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                Profile.btn1 = false;
                Profile.btn2 = true; 
            }

        
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == 0)
            {
                Profile.btn3 = true;
                Profile.btn4 = false;
            }
            else if (comboBox2.SelectedIndex == 1)
            {
                Profile.btn3 = false;
                Profile.btn4 = true;
            }
           


        }
        public static int computer = 0;
  

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
          


            GamePlay.Computer1_down     = Properties.Resources.Car_1___Down;
            GamePlay.Computer1_left     = Properties.Resources.Car_1___Right;
            GamePlay.Computer1_right    = Properties.Resources.Car_1___Left;
            GamePlay.Computer1_up       = Properties.Resources.Car_1___Up; ;
            GamePlay.Computer1          = Properties.Resources.Car_1;
            GamePlay.Computer2_down     = Properties.Resources.Car_1___Down;
            GamePlay.Computer2_left     = Properties.Resources.Car_1___Right;
            GamePlay.Computer2_right    = Properties.Resources.Car_1___Left;
            GamePlay.Computer2_up       = Properties.Resources.Car_1___Up; ;
            GamePlay.Computer2          = Properties.Resources.Car_1;


            comboBox1.Enabled = false;
            if(checkBox1.Checked == false  )
            comboBox1.Enabled = true;

           
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        


            GamePlay.Computer1_down  = Properties.Resources.Car_1___Down;
            GamePlay.Computer1_left  = Properties.Resources.Car_1___Right;
            GamePlay.Computer1_right = Properties.Resources.Car_1___Left;
            GamePlay.Computer1_up    = Properties.Resources.Car_1___Up; ;
            GamePlay.Computer1       = Properties.Resources.Car_1;
            GamePlay.Computer2_down  = Properties.Resources.Car_1___Down;
            GamePlay.Computer2_left  = Properties.Resources.Car_1___Right;
            GamePlay.Computer2_right = Properties.Resources.Car_1___Left;
            GamePlay.Computer2_up    = Properties.Resources.Car_1___Up; ;
            GamePlay.Computer2       = Properties.Resources.Car_1;

            comboBox2.Enabled = false;
            if (checkBox2.Checked == false)
                comboBox2.Enabled = true;

    
        }
    }
}

