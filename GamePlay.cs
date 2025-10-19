
using Racing.Resources;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Racing
{

    public partial class GamePlay : Form
    {


        public static int l = 0;
        /*  bool Pkeydown = false, Pkeyup = false, Pkeyright = false, Pkeyleft = false,
               Tkeydown = false, Tkeyup = false, Tkeyright = false, Tkeyleft = false,
               keygun = false;*/
     
        int  speed  = 0, speed2 = 0, v = 1, pls = 0, nintro = 1;
        int  m = 1, PoliceSpeed = 5, ThiefSpeed = 5;
        bool f = true;
        bool moveup  = false, movedown  = false, moveright  = false, moveleft  = false;
        bool moveup2 = false, movedown2 = false, moveright2 = false, moveleft2 = false;
        bool Ammo = false;

        Random r = new Random();
        PictureBox Goal = new PictureBox();
        List<PictureBox> Blocks = new List<PictureBox>();
        List<PictureBox> Lights = new List<PictureBox>();
        HashSet<ProgressBar> plistDown  = new HashSet<ProgressBar>();
        HashSet<ProgressBar> plistleft  = new HashSet<ProgressBar>();
        HashSet<ProgressBar> plistright = new HashSet<ProgressBar>();
        HashSet<ProgressBar> plistup    = new HashSet<ProgressBar>();
        WMPLib.WindowsMediaPlayer intro = new WMPLib.WindowsMediaPlayer();
        WMPLib.WindowsMediaPlayer speedsound = new WMPLib.WindowsMediaPlayer();
        WMPLib.WindowsMediaPlayer oh_no = new WMPLib.WindowsMediaPlayer();


        public static Image Car1, Car_up,  Car_down,  Car_left,  Car_right;
        public static Image Car2, Car1_up, Car1_down, Car1_left, Car1_right;
        public static Image Computer1, Computer1_up, Computer1_down, Computer1_left, Computer1_right;   
        public static Image Computer2, Computer2_up, Computer2_down, Computer2_left, Computer2_right;
        int count;
        int count0;
        public static int count1 = 0;


        int gametime = 0;
        private async void timer1_Tick(object sender, EventArgs e)
        {

            speed = 0;
            speed2 = 0;
            
            if (nintro == 1)
            {
                intro.URL = "3 2 1 go.mp3";
                intro.controls.play();
                nintro = 2;
                int speedBoostDuration = 1000;
                await Task.Delay(speedBoostDuration);
               
            }
            iffun();



        }
        private async void iffun()
        {
            if (second > 0)
            {

                label1.Text = second.ToString();
                if (second == 1)
                {
                    int speedBoostDuration = 1000;
                    await Task.Delay(speedBoostDuration);
                }
                second--;


            }
            else if (second == 0)
            {
                label1.Text = "GO!";
                second--;
                
            }
            else
            {
                label1.Visible = false;
                label1.Enabled = false;
                speed = 15; speed2 = 15;
                pls = 1;
                timer2.Start();
                timer1.Enabled = false;
            }
        }
        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                moveleft = true;
            }
            if (e.KeyCode == Keys.Right)
            {
                moveright = true;
            }
            if (e.KeyCode == Keys.Up)
            {
                moveup = true;

            }
            if (e.KeyCode == Keys.Down)
            {
                movedown = true;
            }
            if (e.KeyCode == Keys.A)
            {
                moveleft2 = true;
            }
            if (e.KeyCode == Keys.D)
            {
                moveright2 = true;
            }
            if (e.KeyCode == Keys.W)
            {
                moveup2 = true;

            }
            if (e.KeyCode == Keys.S)
            {
                movedown2 = true;
            }
        }
        private void KeyIsUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                moveleft = false;
            }
            if (e.KeyCode == Keys.Right)
            {
                moveright = false;
            }
            if (e.KeyCode == Keys.Up)
            {
                moveup = false;

            }
            if (e.KeyCode == Keys.Down)
            {
                movedown = false;
            }
            if (e.KeyCode == Keys.A)
            {
                moveleft2 = false;
            }
            if (e.KeyCode == Keys.D)
            {
                moveright2 = false;
            }
            if (e.KeyCode == Keys.W)
            {
                moveup2 = false;

            }
            if (e.KeyCode == Keys.S)
            {
                movedown2 = false;
            }


        }
        bool iscol;

        private void GamePlay_Load(object sender, EventArgs e)
        {
            textBox2.Text = "Player1: " + Program.player1Name;
            textBox5.Text = "Player2: " + Program.player2Name;
            count = newGame.computer;
                 if (count == 0)
            {


                if (Profile.btn1 == true)
                { pictureBox3.Image = Car1; }

                if (Profile.btn2 == true)
                { pictureBox3.Image = Car2; }

                if (Profile.btn3 == true)
                { pictureBox4.Image = Car1; }

                if (Profile.btn4 == true)
                { pictureBox4.Image = Car2; }
            }
            else if (count == 1)
            {
                pictureBox3.Image = Computer1;
                if (Profile.btn3 == true)
                {
                    pictureBox4.Image = Car1;

                }
                else
                if (Profile.btn4 == true)
                {
                    pictureBox4.Image = Car2;

                }


            }
            else if (count == 2)
            {
                pictureBox4.Image = Computer1;
                if (Profile.btn1 == true)
                {
                    pictureBox3.Image = Car1;
                }
                else
                if (Profile.btn2 == true)
                {
                    pictureBox3.Image = Car2;

                }
            }
            else if (count == 3)
            {
                pictureBox3.Image = Computer1;
                pictureBox4.Image = Computer1;
                
            }
        }


        WMPLib.WindowsMediaPlayer gamesong = new WMPLib.WindowsMediaPlayer();
        private Timer gameTimer;
        private int second            = 3;
        private int elapsedMinutes    = 0;
        private int elapsedSeconds    = 0;
        private int elapsedmilSeconds = 0;

        bool bum   = false, bum2  = false;
        bool bumd  = false, bumd2 = false;
        bool bumr  = false, bumr2 = false;
        bool bumup = false, bumup2 = false;
        bool bumin = false, bumin2 = false;

        bool a1 = true, b1 = true, a5 = true, b5 = true;
        bool a2 = true, b2 = true, a6 = true, b6 = true;

        private void currentToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void endGameToolStripMenuItem_Click(object sender, EventArgs e)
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
        int zzzzz = 0;
        private void timer3_Tick(object sender, EventArgs e)
        {
            gametime++;
            zzzzz++;
        }

        bool a3 = true, b3 = true, a7 = true, b7 = true;
        bool a4 = true, b4 = true, a8 = true, b8 = true;
        bool a9 = true, b9 = true;

        private void Moving1()
        {
            if ( moveleft   == true && pictureBox3.Left > 0   && bumin  == false )
            {

                if (bum == false)
                {

                    if (bumin == false)
                    {
                        pictureBox3.Left -= speed;


                        pictureBox3.Image = Car_right;

                        pictureBox3.Size = new Size(45, 19);

                    }
                    else
                    {
                        pictureBox3.Left -= 0;

                        pictureBox3.Image = Car_right;

                        pictureBox3.Size = new Size(45, 19);
                    }
                }
                else
                {
                    pictureBox3.Left -= speed - 5;


                    pictureBox3.Image = Car_right;


                    ;


                    pictureBox3.Size = new Size(45, 19);
                }



            }
            if ( moveright  == true && pictureBox3.Left < 840 && bumr   == false )
            {
                if (bum == false)
                {
                    if (bumr == false)
                    {
                        pictureBox3.Left += speed;


                        pictureBox3.Image = Car_left;

                        pictureBox3.Size = new Size(45, 19);
                    }

                    else
                    {
                        pictureBox3.Left += speed - 0;

                        pictureBox3.Image = Car_left;

                        pictureBox3.Size = new Size(45, 19);
                    }
                }
                else
                {
                    pictureBox3.Left += speed - 5;


                    pictureBox3.Image = Car_left;

                    pictureBox3.Size = new Size(45, 19);
                }
            }
            if ( moveup     == true && pictureBox3.Top  > 172 && bumup  == false )
            {
                if (bum == false)
                {
                    if (bumup == false)
                    {
                        pictureBox3.Top -= speed;


                        pictureBox3.Image = Car_up;

                        pictureBox3.Size = new Size(25, 45);
                    }
                    else
                    {
                        pictureBox3.Top -= speed - 0;


                        pictureBox3.Image = Car_up;

                        pictureBox3.Size = new Size(25, 45);
                    }
                }
                else
                {
                    pictureBox3.Top -= speed - 5;


                    pictureBox3.Image = Car_up;

                    pictureBox3.Size = new Size(25, 45);
                }
            }
            if ( movedown   == true && pictureBox3.Top  < 477 && bumd   == false )
            {
                if (bum == false)
                {
                    if (bumd == false)
                    {
                        pictureBox3.Top += speed;


                        pictureBox3.Image = Car_down;

                        pictureBox3.Size = new Size(25, 45);
                    }
                    else
                    {
                        pictureBox3.Top += speed - 0;

                        pictureBox3.Image = Car_down;

                        pictureBox3.Size = new Size(25, 45);
                    }
                }
                else
                {
                    pictureBox3.Top += speed - 5;


                    pictureBox3.Image = Car_down;

                    pictureBox3.Size = new Size(25, 45);
                }
            }
            if ( moveleft2  == true && pictureBox4.Left > 0   && bumin2 == false )
            {
                if (bum2 == false)
                {

                    if (bumin2 == false)
                    {
                        pictureBox4.Left -= speed2;


                        pictureBox4.Image = Car1_right;

                        pictureBox4.Size = new Size(45, 19);

                    }
                    else
                    {
                        pictureBox4.Left -= 0;

                        pictureBox4.Image = Car1_right;

                        pictureBox4.Size = new Size(45, 19);

                    }
                }
                else
                {
                    pictureBox4.Left -= speed2 - 5;


                    pictureBox4.Image = Car1_right;

                    pictureBox4.Size = new Size(45, 19);
                }
            }
            if ( moveright2 == true && pictureBox4.Left < 840 && bumr2  == false )
            {
                if (bum2 == false)
                {
                    if (bumr2 == false)
                    {
                        pictureBox4.Left += speed2;


                        pictureBox4.Image = Car1_left;

                        pictureBox4.Size = new Size(45, 19);
                    }
                    else
                    {
                        pictureBox4.Left += 0;


                        pictureBox4.Image = Car1_left;

                        pictureBox4.Size = new Size(45, 19);
                    }
                }
                else
                {
                    pictureBox4.Left += speed2 - 5;


                    pictureBox4.Image = Car1_left;

                    pictureBox4.Size = new Size(45, 19);
                }
            }
            if ( moveup2    == true && pictureBox4.Top  > 172 && bumup2 == false )
            {

                if (bum2 == false)
                {
                    if (bumup2 == false)
                    {
                        pictureBox4.Top -= speed2;


                        pictureBox4.Image = Car1_up;

                        pictureBox4.Size = new Size(25, 45);
                    }
                    else
                    {
                        pictureBox4.Top -= 0;


                        pictureBox4.Image = Car1_up;

                        pictureBox4.Size = new Size(25, 45);
                    }
                }
                else
                {
                    pictureBox4.Top -= speed2 - 5;


                    pictureBox4.Image = Car1_up;

                    pictureBox4.Size = new Size(25, 45);
                }


            }
            if ( movedown2  == true && pictureBox4.Top  < 477 && bumd2  == false )

            {
                if (bum2 == false)
                {
                    if (bumd2 == false)
                    {
                        pictureBox4.Top += speed2;


                        pictureBox4.Image = Car1_down;

                        pictureBox4.Size = new Size(25, 45);
                    }
                    else
                    {
                        pictureBox4.Top += 0;

                        pictureBox4.Image = Car1_down;

                        pictureBox4.Size = new Size(25, 45);
                    }
                }
                else
                {
                    pictureBox4.Top += speed2 - 5;


                    pictureBox4.Image = Car1_down;

                    pictureBox4.Size = new Size(25, 45);
                }
            }
        }
        private void Moving2()
        {
            if ( moveleft   == true && pictureBox3.Left > 0   && bumin  == false )
            {

                if (bum == false)
                {

                    if (bumin == false)
                    {
                        pictureBox3.Left -= speed;


                        pictureBox3.Image = Car1_right;

                        pictureBox3.Size = new Size(45, 19);

                    }
                    else
                    {
                        pictureBox3.Left -= 0;

                        pictureBox3.Image = Car1_right;

                        pictureBox3.Size = new Size(45, 19);
                    }
                }
                else
                {
                    pictureBox3.Left -= speed - 5;


                    pictureBox3.Image = Car1_right;


                    ;


                    pictureBox3.Size = new Size(45, 19);
                }



            }
            if ( moveright  == true && pictureBox3.Left < 840 && bumr   == false )
            {
                if (bum == false)
                {
                    if (bumr == false)
                    {
                        pictureBox3.Left += speed;


                        pictureBox3.Image = Car1_left;

                        pictureBox3.Size = new Size(45, 19);
                    }

                    else
                    {
                        pictureBox3.Left += speed - 0;

                        pictureBox3.Image = Car1_left;

                        pictureBox3.Size = new Size(45, 19);
                    }
                }
                else
                {
                    pictureBox3.Left += speed - 5;


                    pictureBox3.Image = Car1_left;

                    pictureBox3.Size = new Size(45, 19);
                }
            }
            if ( moveup     == true && pictureBox3.Top  > 172 && bumup  == false )
            {
                if (bum == false)
                {
                    if (bumup == false)
                    {
                        pictureBox3.Top -= speed;


                        pictureBox3.Image = Car1_up;

                        pictureBox3.Size = new Size(25, 45);
                    }
                    else
                    {
                        pictureBox3.Top -= speed - 0;


                        pictureBox3.Image = Car1_up;

                        pictureBox3.Size = new Size(25, 45);
                    }
                }
                else
                {
                    pictureBox3.Top -= speed - 5;


                    pictureBox3.Image = Car1_up;

                    pictureBox3.Size = new Size(25, 45);
                }
            }
            if ( movedown   == true && pictureBox3.Top  < 477 && bumd   == false )
            {
                if (bum == false)
                {
                    if (bumd == false)
                    {
                        pictureBox3.Top += speed;


                        pictureBox3.Image = Car1_down;

                        pictureBox3.Size = new Size(25, 45);
                    }
                    else
                    {
                        pictureBox3.Top += speed - 0;

                        pictureBox3.Image = Car1_down;

                        pictureBox3.Size = new Size(25, 45);
                    }
                }
                else
                {
                    pictureBox3.Top += speed - 5;


                    pictureBox3.Image = Car1_down;

                    pictureBox3.Size = new Size(25, 45);
                }
            }
            if ( moveleft2  == true && pictureBox4.Left > 0   && bumin2 == false )
            {
                if (bum2 == false)
                {

                    if (bumin2 == false)
                    {
                        pictureBox4.Left -= speed2;


                        pictureBox4.Image = Car_right;

                        pictureBox4.Size = new Size(45, 19);

                    }
                    else
                    {
                        pictureBox4.Left -= 0;

                        pictureBox4.Image = Car_right;

                        pictureBox4.Size = new Size(45, 19);

                    }
                }
                else
                {
                    pictureBox4.Left -= speed2 - 5;


                    pictureBox4.Image = Car_right;

                    pictureBox4.Size = new Size(45, 19);
                }
            }
            if ( moveright2 == true && pictureBox4.Left < 840 && bumr2  == false )
            {
                if (bum2 == false)
                {
                    if (bumr2 == false)
                    {
                        pictureBox4.Left += speed2;


                        pictureBox4.Image = Car_left;

                        pictureBox4.Size = new Size(45, 19);
                    }
                    else
                    {
                        pictureBox4.Left += 0;


                        pictureBox4.Image = Car_left;

                        pictureBox4.Size = new Size(45, 19);
                    }
                }
                else
                {
                    pictureBox4.Left += speed2 - 5;


                    pictureBox4.Image = Car_left;

                    pictureBox4.Size = new Size(45, 19);
                }
            }
            if ( moveup2    == true && pictureBox4.Top  > 172 && bumup2 == false )
            {

                if (bum2 == false)
                {
                    if (bumup2 == false)
                    {
                        pictureBox4.Top -= speed2;


                        pictureBox4.Image = Car_up;

                        pictureBox4.Size = new Size(25, 45);
                    }
                    else
                    {
                        pictureBox4.Top -= 0;


                        pictureBox4.Image = Car_up;

                        pictureBox4.Size = new Size(25, 45);
                    }
                }
                else
                {
                    pictureBox4.Top -= speed2 - 5;


                    pictureBox4.Image = Car_up;

                    pictureBox4.Size = new Size(25, 45);
                }


            }
            if ( movedown2  == true && pictureBox4.Top  < 477 && bumd2  == false )

            {
                if (bum2 == false)
                {
                    if (bumd2 == false)
                    {
                        pictureBox4.Top += speed2;


                        pictureBox4.Image = Car_down;

                        pictureBox4.Size = new Size(25, 45);
                    }
                    else
                    {
                        pictureBox4.Top += 0;

                        pictureBox4.Image = Car_down;

                        pictureBox4.Size = new Size(25, 45);
                    }
                }
                else
                {
                    pictureBox4.Top += speed2 - 5;


                    pictureBox4.Image = Car_down;

                    pictureBox4.Size = new Size(25, 45);
                }
            }
        }
        private void moving_computer1()
        {
           
                 if ( a1 && pictureBox4.Left  < 735 )
            {
               
                pictureBox4.Image = Computer1_right;
                pictureBox4.Left += speed;

            }
            else if ( a2 && pictureBox4.Top   < 437 )
            {

                pictureBox4.Top += speed - 1;
                pictureBox4.Image = Computer1_down;
                pictureBox4.Size = new Size(25, 45);
                a1 = false;
            }
            else if ( a3 && pictureBox4.Right > 600 )
            {
               
                pictureBox4.Left -= speed - 1;
                pictureBox4.Image = Computer1_left;
                pictureBox4.Size = new Size(45, 25);
                a2 = false;
            }
            else if ( a4 && pictureBox4.Top   > 310 )
            {
             
                pictureBox4.Top -= speed - 1;
                pictureBox4.Image = Computer1_up;
                pictureBox4.Size = new Size(25, 45);
                a3 = false;
            }
            else if ( a5 && pictureBox4.Left  > 210 )
            {
                
                pictureBox4.Left -= speed - 1;
                pictureBox4.Image = Computer1_left;
                pictureBox4.Size = new Size(45, 25);
                a4 = false;
            }
            else if ( a6 && pictureBox4.Top   < 435 )
            {

                pictureBox4.Top += speed - 1;
                pictureBox4.Image = Computer1_down;
                pictureBox4.Size = new Size(25, 45);
                a5 = false;
            }
            else if ( a7 && pictureBox4.Left  > 85  )
            {
                pictureBox4.Left -= speed - 1;
                pictureBox4.Image = Computer1_left;
                pictureBox4.Size = new Size(45, 25);
                a6 = false;
            }
            else if ( a8 && pictureBox4.Top   > 216 )
            {
                pictureBox4.Top -= speed - 1;
                pictureBox4.Image = Computer1_up;
                pictureBox4.Size = new Size(25, 45);
                a7 = false;
            }
            else if ( a9 && pictureBox4.Left  < 245 )

            if (Profile.btn1 == true)
            {
                if (moveleft == true && pictureBox3.Left > 0 && bumin == false)
                {

                    if (bum == false)
                    {

                        if (bumin == false)
                        {
                            pictureBox3.Left -= speed;


                            pictureBox3.Image = Car_right;

                            pictureBox3.Size = new Size(45, 19);

                        }
                        else
                        {
                            pictureBox3.Left -= 0;

                            pictureBox3.Image = Car_right;

                            pictureBox3.Size = new Size(45, 19);
                        }
                    }
                    else
                    {
                        pictureBox3.Left -= speed - 5;


                        pictureBox3.Image = Car_right;


                        ;


                        pictureBox3.Size = new Size(45, 19);
                    }



                }
                if (moveright == true && pictureBox3.Left < 840 && bumr == false
                     )
                {
                    if (bum == false)
                    {
                        if (bumr == false)
                        {
                            pictureBox3.Left += speed;


                            pictureBox3.Image = Car_left;

                            pictureBox3.Size = new Size(45, 19);
                        }

                        else
                        {
                            pictureBox3.Left += speed - 0;

                            pictureBox3.Image = Car_left;

                            pictureBox3.Size = new Size(45, 19);
                        }
                    }
                    else
                    {
                        pictureBox3.Left += speed - 5;


                        pictureBox3.Image = Car_left;

                        pictureBox3.Size = new Size(45, 19);
                    }
                }
                if (moveup == true && pictureBox3.Top > 172 && bumup == false
                    )
                {
                    if (bum == false)
                    {
                        if (bumup == false)
                        {
                            pictureBox3.Top -= speed;


                            pictureBox3.Image = Car_up;

                            pictureBox3.Size = new Size(25, 45);
                        }
                        else
                        {
                            pictureBox3.Top -= speed - 0;


                            pictureBox3.Image = Car_up;

                            pictureBox3.Size = new Size(25, 45);
                        }
                    }
                    else
                    {
                        pictureBox3.Top -= speed - 5;


                        pictureBox3.Image = Car_up;

                        pictureBox3.Size = new Size(25, 45);
                    }
                }
                if (movedown == true && pictureBox3.Top < 477 && bumd == false
                     )
                {
                    if (bum == false)
                    {
                        if (bumd == false)
                        {
                            pictureBox3.Top += speed;


                            pictureBox3.Image = Car_down;

                            pictureBox3.Size = new Size(25, 45);
                        }
                        else
                        {
                            pictureBox3.Top += speed - 0;

                            pictureBox3.Image = Car_down;

                            pictureBox3.Size = new Size(25, 45);
                        }
                    }
                    else
                    {
                        pictureBox3.Top += speed - 5;


                        pictureBox3.Image = Car_down;

                        pictureBox3.Size = new Size(25, 45);
                    }
                }
            }
            else if (Profile.btn2 == true)
            {
                if (moveleft == true && pictureBox3.Left > 0 && bumin == false)
                {

                    if (bum == false)
                    {

                        if (bumin == false)
                        {
                            pictureBox3.Left -= speed;


                            pictureBox3.Image = Car1_right;

                            pictureBox3.Size = new Size(45, 19);

                        }
                        else
                        {
                            pictureBox3.Left -= 0;

                            pictureBox3.Image = Car1_right;

                            pictureBox3.Size = new Size(45, 19);
                        }
                    }
                    else
                    {
                        pictureBox3.Left -= speed - 5;


                        pictureBox3.Image = Car1_right;


                        ;


                        pictureBox3.Size = new Size(45, 19);
                    }



                }
                if (moveright == true && pictureBox3.Left < 840 && bumr == false
                     )
                {
                    if (bum == false)
                    {
                        if (bumr == false)
                        {
                            pictureBox3.Left += speed;


                            pictureBox3.Image = Car1_left;

                            pictureBox3.Size = new Size(45, 19);
                        }

                        else
                        {
                            pictureBox3.Left += speed - 0;

                            pictureBox3.Image = Car1_left;

                            pictureBox3.Size = new Size(45, 19);
                        }
                    }
                    else
                    {
                        pictureBox3.Left += speed - 5;


                        pictureBox3.Image = Car1_left;

                        pictureBox3.Size = new Size(45, 19);
                    }
                }
                if (moveup == true && pictureBox3.Top > 172 && bumup == false
                    )
                {
                    if (bum == false)
                    {
                        if (bumup == false)
                        {
                            pictureBox3.Top -= speed;


                            pictureBox3.Image = Car1_up;

                            pictureBox3.Size = new Size(25, 45);
                        }
                        else
                        {
                            pictureBox3.Top -= speed - 0;


                            pictureBox3.Image = Car1_up;

                            pictureBox3.Size = new Size(25, 45);
                        }
                    }
                    else
                    {
                        pictureBox3.Top -= speed - 5;


                        pictureBox3.Image = Car1_up;

                        pictureBox3.Size = new Size(25, 45);
                    }
                }
                if (movedown == true && pictureBox3.Top < 477 && bumd == false
                     )
                {
                    if (bum == false)
                    {
                        if (bumd == false)
                        {
                            pictureBox3.Top += speed;


                            pictureBox3.Image = Car1_down;

                            pictureBox3.Size = new Size(25, 45);
                        }
                        else
                        {
                            pictureBox3.Top += speed - 0;

                            pictureBox3.Image = Car1_down;

                            pictureBox3.Size = new Size(25, 45);
                        }
                    }
                    else
                    {
                        pictureBox3.Top += speed - 5;


                        pictureBox3.Image = Car1_down;

                        pictureBox3.Size = new Size(25, 45);
                    }
                }
            }
        }
        private void moving_computer2()
        {

                 if ( b1 && pictureBox3.Left < 790 )
            {
                
                pictureBox3.Left += speed - 1;

            }
            else if ( b2 && pictureBox3.Top  < 455 )
            {
              
                    pictureBox3.Image = Computer2_down;
                    pictureBox3.Size = new Size(25, 45);

                    pictureBox3.Top += speed - 1;
                

                    b1 = false;
            }
            else if ( b3 && pictureBox3.Left > 515 )
            {
               
                pictureBox3.Left -= speed - 1;
                pictureBox3.Image = Computer2_right;
                pictureBox3.Size = new Size(45,25);
                b2 = false;
            }
            else if ( b4 && pictureBox3.Top  > 321 )
            {
                
                pictureBox3.Top -= speed - 1;
                pictureBox3.Image = Computer2_up;
                pictureBox3.Size = new Size(25,45);
                b3 = false;
            }
            else if ( b5 && pictureBox3.Left > 254 )
            {

                pictureBox3.Left -= speed - 1;
                pictureBox3.Image = Computer2_right;
                pictureBox3.Size = new Size(45, 25);
                b4 = false;
            }
            else if ( b6 && pictureBox3.Top  < 450 )
            {
               

                pictureBox3.Top += speed - 1;
                pictureBox3.Image = Computer2_down;
                pictureBox3.Size = new Size(25, 45);
                b5 = false;
            }
            else if ( b7 && pictureBox3.Left > 40  )
            {
                pictureBox3.Left -= speed - 1;
                pictureBox3.Image = Computer2_right;
                pictureBox3.Size = new Size(45, 25);
                b6 = false;
            }
            else if ( b8 && pictureBox3.Top  > 199 )
            {
              
                pictureBox3.Top -= speed - 1;
                pictureBox3.Image = Computer2_up;
                pictureBox3.Size = new Size(25, 45);
                b7 = false;
            }
            else if ( b9 && pictureBox3.Left < 245 )
            {
                pictureBox3.Left += speed - 1;
                pictureBox3.Image = Computer2_left;
                pictureBox3.Size = new Size(45, 25);

                b8 = false;

            }

            
            if (Profile.btn3 == true)
            {
                if (moveleft2 == true && pictureBox4.Left > 0 && bumin2 == false
                      )
                {
                    if (bum2 == false)
                    {

                        if (bumin2 == false)
                        {
                            pictureBox4.Left -= speed2;


                            pictureBox4.Image = Car_right;

                            pictureBox4.Size = new Size(45, 19);

                        }
                        else
                        {
                            pictureBox4.Left -= 0;

                            pictureBox4.Image = Car_right;

                            pictureBox4.Size = new Size(45, 19);

                        }
                    }
                    else
                    {
                        pictureBox4.Left -= speed2 - 5;


                        pictureBox4.Image = Car_right;

                        pictureBox4.Size = new Size(45, 19);
                    }
                }
                if (moveright2 == true && pictureBox4.Left < 840 && bumr2 == false
                    )
                {
                    if (bum2 == false)
                    {
                        if (bumr2 == false)
                        {
                            pictureBox4.Left += speed2;


                            pictureBox4.Image = Car_left;

                            pictureBox4.Size = new Size(45, 19);
                        }
                        else
                        {
                            pictureBox4.Left += 0;


                            pictureBox4.Image = Car_left;

                            pictureBox4.Size = new Size(45, 19);
                        }
                    }
                    else
                    {
                        pictureBox4.Left += speed2 - 5;


                        pictureBox4.Image = Car_left;

                        pictureBox4.Size = new Size(45, 19);
                    }
                }
                if (moveup2 == true && pictureBox4.Top > 172 && bumup2 == false
                    )
                {

                    if (bum2 == false)
                    {
                        if (bumup2 == false)
                        {
                            pictureBox4.Top -= speed2;


                            pictureBox4.Image = Car_up;

                            pictureBox4.Size = new Size(25, 45);
                        }
                        else
                        {
                            pictureBox4.Top -= 0;


                            pictureBox4.Image = Car_up;

                            pictureBox4.Size = new Size(25, 45);
                        }
                    }
                    else
                    {
                        pictureBox4.Top -= speed2 - 5;


                        pictureBox4.Image = Car_up;

                        pictureBox4.Size = new Size(25, 45);
                    }


                }
                if (movedown2 == true && pictureBox4.Top < 477 && bumd2 == false)

                {
                    if (bum2 == false)
                    {
                        if (bumd2 == false)
                        {
                            pictureBox4.Top += speed2;


                            pictureBox4.Image = Car_down;

                            pictureBox4.Size = new Size(25, 45);
                        }
                        else
                        {
                            pictureBox4.Top += 0;

                            pictureBox4.Image = Car_down;

                            pictureBox4.Size = new Size(25, 45);
                        }
                    }
                    else
                    {
                        pictureBox4.Top += speed2 - 5;


                        pictureBox4.Image = Car_down;

                        pictureBox4.Size = new Size(25, 45);
                    }
                }
            }
            else if (Profile.btn4 == true)
            {
                if (moveleft2 == true && pictureBox4.Left > 0 && bumin2 == false
                      )
                {
                    if (bum2 == false)
                    {

                        if (bumin2 == false)
                        {
                            pictureBox4.Left -= speed2;


                            pictureBox4.Image = Car1_right;

                            pictureBox4.Size = new Size(45, 19);

                        }
                        else
                        {
                            pictureBox4.Left -= 0;

                            pictureBox4.Image = Car1_right;

                            pictureBox4.Size = new Size(45, 19);

                        }
                    }
                    else
                    {
                        pictureBox4.Left -= speed2 - 5;


                        pictureBox4.Image = Car1_right;

                        pictureBox4.Size = new Size(45, 19);
                    }
                }
                if (moveright2 == true && pictureBox4.Left < 840 && bumr2 == false
                    )
                {
                    if (bum2 == false)
                    {
                        if (bumr2 == false)
                        {
                            pictureBox4.Left += speed2;


                            pictureBox4.Image = Car1_left;

                            pictureBox4.Size = new Size(45, 19);
                        }
                        else
                        {
                            pictureBox4.Left += 0;


                            pictureBox4.Image = Car1_left;

                            pictureBox4.Size = new Size(45, 19);
                        }
                    }
                    else
                    {
                        pictureBox4.Left += speed2 - 5;


                        pictureBox4.Image = Car1_left;

                        pictureBox4.Size = new Size(45, 19);
                    }
                }
                if (moveup2 == true && pictureBox4.Top > 172 && bumup2 == false
                    )
                {

                    if (bum2 == false)
                    {
                        if (bumup2 == false)
                        {
                            pictureBox4.Top -= speed2;


                            pictureBox4.Image = Car1_up;

                            pictureBox4.Size = new Size(25, 45);
                        }
                        else
                        {
                            pictureBox4.Top -= 0;


                            pictureBox4.Image = Car1_up;

                            pictureBox4.Size = new Size(25, 45);
                        }
                    }
                    else
                    {
                        pictureBox4.Top -= speed2 - 5;


                        pictureBox4.Image = Car1_up;

                        pictureBox4.Size = new Size(25, 45);
                    }


                }
                if (movedown2 == true && pictureBox4.Top < 477 && bumd2 == false)

                {
                    if (bum2 == false)
                    {
                        if (bumd2 == false)
                        {
                            pictureBox4.Top += speed2;


                            pictureBox4.Image = Car1_down;

                            pictureBox4.Size = new Size(25, 45);
                        }
                        else
                        {
                            pictureBox4.Top += 0;

                            pictureBox4.Image = Car1_down;

                            pictureBox4.Size = new Size(25, 45);
                        }
                    }
                    else
                    {
                        pictureBox4.Top += speed2 - 5;


                        pictureBox4.Image = Car1_down;

                        pictureBox4.Size = new Size(25, 45);
                    }
                }

            }

        }
        private void moving_computer3() {

                 if ( a1 && pictureBox4.Left  < 735 )
            {

                pictureBox4.Image = Computer1_right;
                pictureBox4.Left += speed-1;

            }
            else if ( a2 && pictureBox4.Top   < 437 )
            {

                pictureBox4.Top += speed - 1;
                pictureBox4.Image = Computer1_down;
                pictureBox4.Size = new Size(25, 45);
                a1 = false;
            }
            else if ( a3 && pictureBox4.Right > 600 )
            {

                pictureBox4.Left -= speed - 1;
                pictureBox4.Image = Computer1_left;
                pictureBox4.Size = new Size(45, 25);
                a2 = false;
            }
            else if ( a4 && pictureBox4.Top   > 310 ) 
            {

                pictureBox4.Top -= speed - 1;
                pictureBox4.Image = Computer1_up;
                pictureBox4.Size = new Size(25, 45);
                a3 = false;
            }
            else if ( a5 && pictureBox4.Left  > 210 )
            {

                pictureBox4.Left -= speed - 1;
                pictureBox4.Image = Computer1_left;
                pictureBox4.Size = new Size(45, 25);
                a4 = false;
            }
            else if ( a6 && pictureBox4.Top   < 435 )
            {

                pictureBox4.Top += speed - 1;
                pictureBox4.Image = Computer1_down;
                pictureBox4.Size = new Size(25, 45);
                a5 = false;
            }
            else if ( a7 && pictureBox4.Left  > 85  )
            {
                pictureBox4.Left -= speed - 1;
                pictureBox4.Image = Computer1_left;
                pictureBox4.Size = new Size(45, 25);
                a6 = false;
            }
            else if ( a8 && pictureBox4.Top   > 216 )
            {
                pictureBox4.Top -= speed - 1;
                pictureBox4.Image = Computer1_up;
                pictureBox4.Size = new Size(25, 45);
                a7 = false;
            }
            else if ( a9 && pictureBox4.Left  < 245 )
            {

                pictureBox4.Left += speed - 1;
                pictureBox4.Image = Computer1_right;
                pictureBox4.Size = new Size(45, 25);

                a8 = false;

            }

                 if ( b1 && pictureBox3.Left < 790 )
            {

                pictureBox3.Left += speed ;

            }
            else if ( b2 && pictureBox3.Top  < 455 )
            {

                pictureBox3.Image = Computer2_down;
                pictureBox3.Size = new Size(25, 45);

                pictureBox3.Top += speed ;


                b1 = false;
            }
            else if ( b3 && pictureBox3.Left > 515 )
            {

                pictureBox3.Left -= speed;
                pictureBox3.Image = Computer2_right;
                pictureBox3.Size = new Size(45, 25);
                b2 = false;
            }
            else if ( b4 && pictureBox3.Top  > 321 )
            {

                pictureBox3.Top -= speed ;
                pictureBox3.Image = Computer2_up;
                pictureBox3.Size = new Size(25, 45);
                b3 = false;
            }
            else if ( b5 && pictureBox3.Left > 254 )
            {

                pictureBox3.Left -= speed ;
                pictureBox3.Image = Computer2_right;
                pictureBox3.Size = new Size(45, 25);
                b4 = false;
            }
            else if ( b6 && pictureBox3.Top  < 450 ) 
            {


                pictureBox3.Top += speed ;
                pictureBox3.Image = Computer2_down;
                pictureBox3.Size = new Size(25, 45);
                b5 = false;
            }
            else if ( b7 && pictureBox3.Left > 40  )
            {
                pictureBox3.Left -= speed - 2;
                pictureBox3.Image = Computer2_right;
                pictureBox3.Size = new Size(45, 25);
                b6 = false;
            }
            else if ( b8 && pictureBox3.Top  > 199 )
            {

                pictureBox3.Top -= speed ;
                pictureBox3.Image = Computer2_up;
                pictureBox3.Size = new Size(25, 45);
                b7 = false;
            }
            else if ( b9 && pictureBox3.Left < 245 )
            {
                pictureBox3.Left += speed ;
                pictureBox3.Image = Computer2_left;
                pictureBox3.Size = new Size(45, 25);

                b8 = false;

            }

        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (pls == 1)
            {

                gamesong.URL = "game voice.mp3";
                gamesong.controls.play();
                pls = 2;
            }

            foreach (Control c in this.Controls)
            {
                if (c is Button)
                {
                    c.Visible = false;
                    c.Enabled = false;
                }
            }

           
            //من هون وانزل الكود 
            if (count== 0 ) {
                if (Profile.btn1 == true)
                    Moving1();
                else if (Profile.btn2 == true)
                    Moving2();
            }else if(count == 1 )
            {
                moving_computer2();
            }
            else if (count == 2 )
            {  
                moving_computer1();
            }
            else if (count == 3)
            {
                moving_computer3();
                
            }



                if ((pictureBox3.Bounds.IntersectsWith(panel7.Bounds) || pictureBox4.Bounds.IntersectsWith(panel7.Bounds)))
            {
                Form1 d = new Form1();


                if (pictureBox3.Bounds.IntersectsWith(panel7.Bounds))
                {

                    timer2.Enabled = false;
                    if (m == 1)
                    {
                        m = 2;
                        gamesong.controls.stop();
                        Program.gameTime += zzzzz - 3;
                        MessageBox.Show("The winner is Racer 1\nTime: " + elapsedMinutes + " : " + elapsedSeconds);
                        gamesong.controls.stop();
                        d.Show();
                        this.Visible = false;
                    }

                }

                else
                {
                    timer2.Enabled = false;
                    if (m == 1)
                    {
                        m = 2;
                        gamesong.controls.stop();
                        MessageBox.Show("The winner is Racer 2\n" + "Time: " + elapsedMinutes + " : " + elapsedSeconds);
                        d.Show();
                        this.Visible = false;

                    }
                }
            }
            elapsedmilSeconds++;

            if (elapsedmilSeconds % 8 == 0 && elapsedmilSeconds >= 08)
            {
                elapsedSeconds++;

                // elapsedMinutes++;   
                elapsedmilSeconds = 0;
            }
            if (elapsedSeconds == 60)
            {
                elapsedMinutes++;
                elapsedSeconds = 0;
            }

            textBox3.Text = $"Time: {elapsedMinutes} : {elapsedSeconds} ";
            textBox6.Text = $"Time: {elapsedMinutes} : {elapsedSeconds} ";

            if (elapsedMinutes == 1 && elapsedmilSeconds % 8 == 0)
            {

                timer2.Enabled = false;


                gamesong.controls.stop();
                MessageBox.Show("End time !");


                this.Close();

            }





            carCollideWithObjAsync();






        }
     
     
      
        bool power = false;
        int duration = 30, level = 1;

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
   
        }
        private void button1_Click(object sender, EventArgs e)
        {

        }
        private void button2_Click(object sender, EventArgs e)
        {

        }
        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }
        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
           

        }
        private void progressBar7_Click(object sender, EventArgs e)
        {

        }
        private void progressBar8_Click(object sender, EventArgs e)
        {

        }
        private void slow_down_Click(object sender, EventArgs e)
        {

        }
        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }
        private void coin1_Click(object sender, EventArgs e)
        {

        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private int collisionCount_car1 = 0;

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }
        private void newToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }
        private void button16_Click(object sender, EventArgs e)
        {

        }
        private void pictureBox4_Click(object sender, EventArgs e)
        {
       
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private int collisionCount_car2 = 0;
        private int sf = 5;


        private async Task carCollideWithObjAsync()
        {
            /*   plistDown.Add(progressBar2); plistDown.Add(progressBar7); plistDown.Add(progressBar8);
              plistDown.Add(progressBar9); plistDown.Add(progressBar10); plistDown.Add(progressBar11); plistDown.Add(progressBar14);
               plistleft.Add(progressBar1); plistleft.Add(progressBar3); plistleft.Add(progressBar4); 
               plistleft.Add(progressBar12); plistleft.Add(progressBar13);
               plistleft.Add(progressBar5); plistleft.Add(progressBar6);
               plistright.Add(progressBar15); plistright.Add(progressBar16); plistright.Add(progressBar17); plistright.Add(progressBar18);*/
            plistleft.Add(progressBar1); plistleft.Add(progressBar2); plistleft.Add(progressBar3); plistleft.Add(progressBar4);
            plistright.Add(progressBar5); plistright.Add(progressBar6); plistright.Add(progressBar7);
            plistDown.Add(progressBar8); plistDown.Add(progressBar9);
            plistup.Add(progressBar10); plistup.Add(progressBar11); plistup.Add(progressBar12);


            Rectangle car1 = pictureBox3.Bounds;
            Rectangle car2 = pictureBox4.Bounds;
            Rectangle coin_1 = coin1.Bounds;
            Rectangle coin_2 = coin2.Bounds;
            Rectangle coin_3 = coin3.Bounds;
            Rectangle coin_4 = coin4.Bounds;
            Rectangle coin_5 = coin5.Bounds;
            Rectangle coin_6 = coin6.Bounds;




            Rectangle s = speed_z.Bounds;
            Rectangle sd = slow_down.Bounds;
            Rectangle sd2 = slow_down_2.Bounds;





            foreach (Control c in this.Controls)
            {
                if (c is Button)
                {
                    if (pictureBox3.Bounds.IntersectsWith(c.Bounds))
                    {

                        bum = true;
                        break;
                    }

                    bum = false;

                }

            }
            foreach (Control c in plistright)
            {

                if (pictureBox3.Bounds.IntersectsWith(c.Bounds))
                {

                    bumr = true;
                    break;
                }

                bumr = false;



            }
            foreach (Control c in plistright)
            {

                if (pictureBox4.Bounds.IntersectsWith(c.Bounds))
                {

                    bumr2 = true;
                    break;
                }

                bumr2 = false;



            }
            foreach (Control c in plistDown)
            {

                if (pictureBox3.Bounds.IntersectsWith(c.Bounds))
                {

                    bumd = true;
                    break;
                }

                bumd = false;



            }
            foreach (Control c in plistDown)
            {

                if (pictureBox4.Bounds.IntersectsWith(c.Bounds))
                {

                    bumd2 = true;
                    break;
                }

                bumd2 = false;



            }
            foreach (Control c in plistup)
            {

                if (pictureBox3.Bounds.IntersectsWith(c.Bounds))
                {

                    bumup = true;
                    break;
                }

                bumup = false;



            }
            foreach (Control c in plistup)
            {

                if (pictureBox4.Bounds.IntersectsWith(c.Bounds))
                {

                    bumup2 = true;
                    break;
                }

                bumup2 = false;



            }
            foreach (Control c in this.Controls)
            {
                if (c is Button)
                {
                    if (pictureBox4.Bounds.IntersectsWith(c.Bounds))
                    {
                        bum2 = true;

                        break;
                    }

                    bum2 = false;

                }

            }
            foreach (Control c in plistleft)
            {
                if (c is ProgressBar)
                {
                    if (pictureBox3.Bounds.IntersectsWith(c.Bounds))
                    {

                        bumin = true;
                        break;
                    }

                    bumin = false;

                }

            }
            foreach (Control c in plistleft)
            {
                if (c is ProgressBar)
                {
                    if (pictureBox4.Bounds.IntersectsWith(c.Bounds))
                    {

                        bumin2 = true;
                        break;
                    }

                    bumin2 = false;

                }

            }
            if (l == 1)
            {
                textBox4.Text = "Level : 2";
            }
            if (l == 2)
            {
                textBox4.Text = "Level : 3";
            }
            if (l == 2)
            {
                coin1.Visible = true;

                if (car1.IntersectsWith(coin_1) || car2.IntersectsWith(coin_1))
                {

                    coin1.Visible = false;
                    coin1.Location = new Point(900, 0);
                    WMPLib.WindowsMediaPlayer wmp = new WMPLib.WindowsMediaPlayer();
                    wmp.URL = "coin.mp3";
                    wmp.controls.play();
                    int speedBoostDuration = 1000;
                    await Task.Delay(speedBoostDuration);
                    wmp.controls.stop();
                    if (car1.IntersectsWith(coin_1))
                    {
                        Program.collisionCount_car1++;

                    }
                    else
                        Program.collisionCount_car2++;

                }
            }
            if (car1.IntersectsWith(coin_2) || car2.IntersectsWith(coin_2))
            {

                coin2.Visible = false;
                coin2.Location = new Point(900, 0);
                WMPLib.WindowsMediaPlayer wmp = new WMPLib.WindowsMediaPlayer();
                wmp.URL = "coin.mp3";
                wmp.controls.play();
                int speedBoostDuration = 1000;
                await Task.Delay(speedBoostDuration);
                wmp.controls.stop();
                if (car1.IntersectsWith(coin_2))
                {
                    Program.collisionCount_car1++;

                }
                else
                    Program.collisionCount_car2++;

            }
            if (l == 2 || l == 1)
            {
                coin3.Visible = true;

                if (car1.IntersectsWith(coin_3) || car2.IntersectsWith(coin_3))
                {


                    coin3.Visible = false;
                    coin3.Location = new Point(900, 0);
                    WMPLib.WindowsMediaPlayer wmp = new WMPLib.WindowsMediaPlayer();
                    wmp.URL = "coin.mp3";
                    wmp.controls.play();
                    int speedBoostDuration = 1000;
                    await Task.Delay(speedBoostDuration);
                    wmp.controls.stop();
                    if (car1.IntersectsWith(coin_3))
                    {
                        Program.collisionCount_car1++;

                    }
                    else
                        Program.collisionCount_car2++;

                }
               
            }
            if (car1.IntersectsWith(coin_4) || car2.IntersectsWith(coin_4))
            {

                coin4.Visible = false;
                coin4.Location = new Point(900, 0);
                WMPLib.WindowsMediaPlayer wmp = new WMPLib.WindowsMediaPlayer();
                wmp.URL = "coin.mp3";
                wmp.controls.play();
                int speedBoostDuration = 1000;
                await Task.Delay(speedBoostDuration);
                wmp.controls.stop();
                if (car1.IntersectsWith(coin_4))
                {
                    Program.collisionCount_car1++;

                }
                else
                    Program.collisionCount_car2++;

            }

            

                if (car1.IntersectsWith(coin_5) || car2.IntersectsWith(coin_5))
                {


                    coin5.Visible = false;
                    coin5.Location = new Point(900, 0);
                    WMPLib.WindowsMediaPlayer wmp = new WMPLib.WindowsMediaPlayer();
                    wmp.URL = "coin.mp3";
                    wmp.controls.play();
                    int speedBoostDuration = 1000;
                    await Task.Delay(speedBoostDuration);
                    wmp.controls.stop();
                    if (car1.IntersectsWith(coin_5))
                    {
                    Program.collisionCount_car1++;

                    }
                    else
                    Program.collisionCount_car2++;

                }
            if (l == 2)
            {

                coin6.Visible = true;
                if (car1.IntersectsWith(coin_6) || car2.IntersectsWith(coin_6))
                {

                    coin6.Visible = false;
                    coin6.Location = new Point(900, 0);
                    WMPLib.WindowsMediaPlayer wmp = new WMPLib.WindowsMediaPlayer();
                    wmp.URL = "coin.mp3";
                    wmp.controls.play();
                    int speedBoostDuration = 1000;
                    await Task.Delay(speedBoostDuration);
                    wmp.controls.stop();
                    if (car1.IntersectsWith(coin_6))
                    {
                        Program.collisionCount_car1++;

                    }
                    else
                        Program.collisionCount_car2++;

                }
            }

            if (l == 2 || l==1)
            {

                    speed_z.Visible = true;
                if (car1.IntersectsWith(s) || car2.IntersectsWith(s))
                {
                    speed_z.Visible = false;
                    speed_z.Enabled = false;
                    speed_z.Location = new Point(900, 0);

                    if (car1.IntersectsWith(s))
                    {
                        speedFacter(pictureBox3);

                    }
                    if (car2.IntersectsWith(s))
                    {
                        speedFacter(pictureBox4);


                    }

                }
            }


            if (l == 2 || l==1)
            {
                slow_down.Visible = true;
                if (car1.IntersectsWith(sd) || car2.IntersectsWith(sd))
                {
                    slow_down.Visible = false;
                    slow_down.Location = new Point(900, 0);
                   
                    
                    if (car1.IntersectsWith(sd))
                        slowDown(pictureBox3);

                    if (car2.IntersectsWith(sd))
                        slowDown(pictureBox4);
                }
            }
            if (l == 2)
            {
                slow_down_2.Visible = true;
                if (car1.IntersectsWith(sd2) || car2.IntersectsWith(sd2))
                {
                    slow_down_2.Visible = false;
                    slow_down_2.Location = new Point(900, 0);
                    if (car1.IntersectsWith(sd2))
                        slowDown(pictureBox3);

                    if (car2.IntersectsWith(sd2))
                        slowDown(pictureBox4);
                }
            }



            }
        private async void speedFacter(PictureBox car)
        {

            int speedBoost = 5;
            speedsound.URL = "speed sound.mp3";
            if (car == pictureBox3)
            {

                speedsound.controls.play();
                speed = speed + speedBoost;
                pictureBox2.Enabled = true;
                pictureBox2.Visible = true;
                label2.Enabled = true;
                label2.Visible = true;
            }
            else if (car == pictureBox4)
            {

                speedsound.controls.play();
                speed2 = speed2 + speedBoost;
                pictureBox2.Enabled = true;
                pictureBox2.Visible = true;
                label3.Enabled = true;
                label3.Visible = true;
            }
            int speedBoostDuration = 2000;
            await Task.Delay(speedBoostDuration);
            if (car == pictureBox3)
            {
                speedsound.controls.stop();
                speed = speed - speedBoost;
                pictureBox2.Enabled = false;
                pictureBox2.Visible = false;
                label2.Enabled = false;
                label2.Visible = false;
            }
            else if (car == pictureBox4)
            {
                speedsound.controls.stop();
                speed2 = speed2 - speedBoost;
                pictureBox2.Enabled = false;
                pictureBox2.Visible = false;
                label3.Enabled = false;
                label3.Visible = false;
            }

        }
        private async void slowDown(PictureBox car)
        {
            int slowBoost = 5;
            // oh_no.URL = "cry.mp3";
            if (car == pictureBox3)
            {
                //  oh_no.controls.play();
                speed = speed - slowBoost;
                pictureBox5.Enabled = true;
                pictureBox5.Visible = true;
                label4.Enabled = true;
                label4.Visible = true;

            }
            else if (car == pictureBox4)
            {
                //   oh_no.controls.play();

                speed2 = speed2 - slowBoost;

                pictureBox5.Enabled = true;
                pictureBox5.Visible = true;
                label5.Enabled = true;
                label5.Visible = true;

            }
            int slowdownDuration = 2000;
            await Task.Delay(slowdownDuration);
            if (car == pictureBox3)
            {
                speed += slowBoost;

                pictureBox5.Enabled = false;
                pictureBox5.Visible = false;
                label4.Enabled = false;
                label4.Visible = false;
                //   oh_no.controls.stop();

            }
            else if (car == pictureBox4)
            {
                speed2 += slowBoost;
                pictureBox5.Enabled = false;
                pictureBox5.Visible = false;
                label5.Enabled = false;
                label5.Visible = false;
                //    oh_no.controls.stop();

            }
            

        }
        public GamePlay()
        {
            InitializeComponent();
            gameTimer = new Timer();
            gameTimer.Interval = 1000;
            gameTimer.Tick += timer2_Tick;
            gameTimer.Start(); 
        }

        



    }
}
