using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;


namespace Racing
{
    public partial class Profile : MainForm
    {
        public static List<Item> AgeList = new List<Item>();
        private bool NewProfile;
        private BACKGROUND_COLOR BackGroundColor;
        private string PlayerImageFileName;
        private PlayerInfo CurrentPlayerInfo;

        public static bool btn1 = false;
        public static bool btn2 = false;
        public static bool btn3 = false;
        public static bool btn4 = false;
        int count = 0;

        public Profile()
        {
            InitializeComponent();
        }
        public Profile(string FormTitle, bool NewProfile) : this()
        {
            this.Text = FormTitle;
            this.NewProfile = NewProfile;
        }

        private void ChangeColorButton(object sender)
        {
            RadioButton RadioBtn = sender as RadioButton;
            if (RadioBtn == null)
                return;
            if (sender.Equals(this.radioButton3))
            {
                this.button2.BackColor = Color.Blue;
                BackGroundColor = BACKGROUND_COLOR.BLUE;

            }
            if (sender.Equals(this.radioButton4))
            {
                this.button2.BackColor = Color.Yellow;
                BackGroundColor = BACKGROUND_COLOR.YELLOW;

            }
            else if (sender.Equals(this.radioButton5))
            {
                this.button2.BackColor = Color.Green;
                BackGroundColor = BACKGROUND_COLOR.GREEN;

            }
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }


        private void Profile_Load(object sender, EventArgs e)
        {

            for (int i = 5; i <= 20; i++)
            {
                Item item = new Item(i, i);
                AgeList.Add(item);
            }
            this.comboBox1.DataSource = AgeList;
            this.comboBox1.DisplayMember = "Text";
            this.comboBox1.ValueMember = "Value";

            if (!NewProfile)
            {
                if (Program.Players.Count != 0)
                {
                    CurrentPlayerInfo = Program.Players[Program.Players.Count - 1];
                    MessageBox.Show($"We will display the information of {CurrentPlayerInfo.Name}");
                    DisplayCurrentPlayerInfo();
                }
                else
                    MessageBox.Show("There is no current profile to show ");
            }


        }
        private void DisplayCurrentPlayerInfo()
        {
            try
            {
                this.textBox1.Text = CurrentPlayerInfo.Name;
                //this.PlayerImagePictureBox.Image = Image.FromFile(CurrentPlayerInfo.PlayerImageFileName);
                if (CurrentPlayerInfo.Gender.Equals(GENDER.MALE))
                {
                    this.radioButton1.Checked = true;
                }
                else
                {
                    this.radioButton2.Checked = true;
                }

                switch (CurrentPlayerInfo.BackgroundColor)
                {
                    case BACKGROUND_COLOR.BLUE:
                        this.radioButton3.Checked = true;
                        break;
                    case BACKGROUND_COLOR.YELLOW:
                        this.radioButton4.Checked = true;
                        break;
                    case BACKGROUND_COLOR.GREEN:
                        this.radioButton5.Checked = true;
                        break;


                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            GamePlay.count1++;
            if (NewProfile)
            {
                if (textBox1.Text.Equals("") || textBox1.Text.Equals(" "))
                {
                    MessageBox.Show("Player name is missing and make sure to choose a car !!");
                }
                else
                {
                    GENDER Gender = GENDER.MALE;
                    if (radioButton1.Checked)
                        Gender = GENDER.MALE;
                    else if (radioButton2.Checked)
                        Gender = GENDER.FEMALE;
                    int Age = (int)this.comboBox1.SelectedValue;
                    PlayerInfo Player;


                    Player = new PlayerInfo(this.textBox1.Text,
                       Age, Gender, BackGroundColor, PlayerImageFileName);

                    if (Program.Ages.Contains(Player.Age) && Program.Names.Contains(Player.Name))
                    {
                        if (Program.Ages.IndexOf(Player.Age) == Program.Names.IndexOf(Player.Name))
                        {
                            MessageBox.Show("This profile is already added to the players list before ");
                        }
                        else
                        {
                            MessageBox.Show("A new profile has been created successfully.");
                            Program.Names.Add(Player.Name);
                            Program.Ages.Add(Player.Age);
                            Program.Players.Add(Player);
                            Program.Players1.Add(Player);
                            MainForm mainForm = new MainForm();
                            mainForm.Show();
                            Hide();

                        }
                    }
                    else
                    {
                        MessageBox.Show("A new profile has been created successfully.");
                        Program.Names.Add(Player.Name);
                        Program.Ages.Add(Player.Age);
                        Program.Players.Add(Player);
                        Program.Players1.Add(Player);
                        MainForm mainForm = new MainForm();
                        mainForm.Show();
                        Hide();

                    }

                }
            }
        }
    
                    
                

            
        
      
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            button7.BackgroundImage = Racing.Properties.Resources.young_brunette_boy_1308_28190_removebg_preview;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            button7.BackgroundImage = Racing.Properties.Resources.cartoon_girl_jpg_removebg_preview;
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            ChangeColorButton(sender);
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            ChangeColorButton(sender);
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            ChangeColorButton(sender);
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            count++;


            if (GamePlay.count1 == 0)
            {
                GamePlay.Car1 = Properties.Resources.Car_1;
                GamePlay.Car_up = Properties.Resources.Car_1___Up;
                GamePlay.Car_down = Properties.Resources.Car_1___Down;
                GamePlay.Car_left = Properties.Resources.Car_1___Left;
                GamePlay.Car_right = Properties.Resources.Car_1___Right;
            }
            else if (GamePlay.count1 == 1)
            {
                
                GamePlay.Car2 = Properties.Resources.Car_1;
                GamePlay.Car1_up = Properties.Resources.Car_1___Up;
                GamePlay.Car1_down = Properties.Resources.Car_1___Down;
                GamePlay.Car1_left = Properties.Resources.Car_1___Left;
                GamePlay.Car1_right = Properties.Resources.Car_1___Right;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {

            count++;
            if (GamePlay.count1 == 0)
            {
               
                GamePlay.Car1 = Properties.Resources.bike;
                GamePlay.Car_up = Properties.Resources.bike_up;
                GamePlay.Car_down = Properties.Resources.bike_down;
                GamePlay.Car_left = Properties.Resources.bike_left;
                GamePlay.Car_right = Properties.Resources.bike_right;
            }
            else if (GamePlay.count1 == 1)
            {
             
                GamePlay.Car2 = Properties.Resources.bike;
                GamePlay.Car1_up = Properties.Resources.bike_up;
                GamePlay.Car1_down = Properties.Resources.bike_down;
                GamePlay.Car1_left = Properties.Resources.bike_left;
                GamePlay.Car1_right = Properties.Resources.bike_right;

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            count++;
            if (GamePlay.count1 == 0)
            {
                
                GamePlay.Car1 = Properties.Resources.basketball;
                GamePlay.Car_up = Properties.Resources.basketball_up;
                GamePlay.Car_down = Properties.Resources.basketball_down;
                GamePlay.Car_left = Properties.Resources.basketball_left;
                GamePlay.Car_right = Properties.Resources.basketball_right;
            }
            else if (GamePlay.count1 == 1)
            {
                
                GamePlay.Car2 = Properties.Resources.basketball;
                GamePlay.Car1_up = Properties.Resources.basketball_up;
                GamePlay.Car1_down = Properties.Resources.basketball_down;
                GamePlay.Car1_left = Properties.Resources.basketball_left;
                GamePlay.Car1_right = Properties.Resources.basketball_right;

            }
        }

        private void button6_Click(object sender, EventArgs e)
        {

            count++;
            if (GamePlay.count1 == 0)
            {
              

                GamePlay.Car1 = Properties.Resources.Motorcycle;
                GamePlay.Car_up = Properties.Resources.Motorcycle_up;
                GamePlay.Car_down = Properties.Resources.Motorcycle_down;
                GamePlay.Car_left = Properties.Resources.Motorcycle_left;
                GamePlay.Car_right = Properties.Resources.Motorcycle_right;
            }
            else if (GamePlay.count1 == 1)
            {

              

                GamePlay.Car2 = Properties.Resources.Motorcycle;
                GamePlay.Car1_up = Properties.Resources.Motorcycle_up;
                GamePlay.Car1_down = Properties.Resources.Motorcycle_down;
                GamePlay.Car1_left = Properties.Resources.Motorcycle_left;
                GamePlay.Car1_right = Properties.Resources.Motorcycle_right;

            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }
    }
    public class Item
    {
        public Item(int V, int T)
        {
            this.Value = V;
            this.Text = T;
        }

        public int Value { set; get; }
        public int Text { set; get; }
    }

}
