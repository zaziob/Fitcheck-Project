using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;

namespace FitCheck_project
{
    public partial class Form5 : Form
    {
        int pipeSpeed = 8;
        int gravity = 15;
        int score = 0;
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }
        private void gamekeyisdown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            { gravity = -15; }
        }

        private void gamekeyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            { gravity = 15; }
        }

        private void endgame()
        {
            gametimer.Stop();
            ScoreText.Text += "game over!!";
        }

        private void gametimerevent(object sender, EventArgs e)
        {
            flappybird.Top += gravity;//ta ythrku 
            pipebottom.Left -= pipeSpeed;
            pipetop.Left -= pipeSpeed;
            ScoreText.Text = "Score:" + score;

            //ta yrj3u ybynu l pipes
            if (pipebottom.Left < -150)
            {
                pipebottom.Left = 800;
                score++;
            }
            if (pipetop.Left < -180)
            {
                pipetop.Left = 950;
                score++;
            }

            if (flappybird.Bounds.IntersectsWith(pipebottom.Bounds) || flappybird.Bounds.IntersectsWith(pipetop.Bounds))
            { endgame(); }

            if (score > 5)

            { pipeSpeed = 15; }
            if (score>2)
            {
                endgame();
                MessageBox.Show("Download the app to continue playing! Stay tuned for more apps from us!", "FitCheck", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                Download.Enabled = true;
            }

            //ta ma ytir bl hawa
            if (flappybird.Top < -25)
            {
                endgame();
            }
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            //this.Close();
        }

        private void Download_Click(object sender, EventArgs e)
        {
            try
            {
                var ps = new ProcessStartInfo("https://flappybird.io") { UseShellExecute = true, Verb = "open" };
                Process.Start(ps);
            }
            catch(Exception) { MessageBox.Show("Check your internet connection"); }
        }
    }
    }
