using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Media;

namespace FitCheck_project
{
    public partial class Form4 : Form
    {
        SoundPlayer _soundplayer = new SoundPlayer(@"C:\Users\marwa\source\repos\FitCheck project\FitCheck project\Resources\mixkit-retro-game-notification-212.wav");
        public static string passingtexttot;
        public static string passingtextbreak;


        public Form4()
        {
            InitializeComponent();
           
        }

       


        private void Form4_Load(object sender, EventArgs e)
        {
        }
        public void splashform()
        {
            Application.Run(new progress());

        }
        private void display_Click(object sender, EventArgs e)
        {
            //Thread splashthread = new Thread(new ThreadStart(splashform));
            //splashthread.Start();
            
            //Thread.Sleep(3000);


            _soundplayer.Play();

            
            
                //breakfast
            string B1 = "Low Calorie Oatmeal Peanut Butter Bars";
            string B2 = "Nutritious Breakfast Bread";
            string L1 = "Entrecote Bercy";
            string L2 = "Goan Grilled Fish";
            string D2 = "Green salad with apple dressing";
            string S2 = "triple fruit yogurt shake";
            string url = "https://api.api-ninjas.com/v1/recipe?query=";
            if ((CaloriesCounter.GetRecipe(B1, url, out string k) != null) && (CaloriesCounter.GetRecipe(B2, url, out string p) != null) && (CaloriesCounter.GetRecipe(L1, url, out string m) != null) && (CaloriesCounter.GetRecipe(L2, url, out string z) != null) && (CaloriesCounter.GetRecipe(D2, url, out string mm) != null) && (CaloriesCounter.GetRecipe(S2, url, out string nn) != null))
            {
                Thread splashthread = new Thread(new ThreadStart(splashform));
                splashthread.Start();
                textBox1.Text = CaloriesCounter.GetRecipe(B1, url, out string a).title;
                textBox2.Text = CaloriesCounter.GetRecipe(B1, url, out string b).ingredients;
                textBox3.Text = CaloriesCounter.GetRecipe(B1, url, out string c).instructions;



                ////breakfast
                //string B2 = "Nutritious Breakfast Bread";
                textBox4.Text = CaloriesCounter.GetRecipe(B2, url, out string d).title;
                textBox5.Text = CaloriesCounter.GetRecipe(B2, url, out string f).ingredients;
                textBox6.Text = CaloriesCounter.GetRecipe(B2, url, out string g).instructions;




                ////lunch
                //string L1 = "Entrecote Bercy";
                textBox7.Text = CaloriesCounter.GetRecipe(L1, url, out string j).title;
                textBox8.Text = CaloriesCounter.GetRecipe(L1, url, out string oo).ingredients;
                textBox9.Text = CaloriesCounter.GetRecipe(L1, url, out string jj).instructions;




                ////lunch
                //string L2 = "Goan Grilled Fish";
                textBox10.Text = CaloriesCounter.GetRecipe(L2, url, out string kk).title;
                textBox11.Text = CaloriesCounter.GetRecipe(L2, url, out string ll).ingredients;
                textBox12.Text = CaloriesCounter.GetRecipe(L2, url, out string yy).instructions;



                ////dinner
                //string D2 = "Green salad with apple dressing";
                textBox13.Text = CaloriesCounter.GetRecipe(D2, url, out string qq).title;
                textBox14.Text = CaloriesCounter.GetRecipe(D2, url, out string ss).ingredients;
                textBox15.Text = CaloriesCounter.GetRecipe(D2, url, out string xx).instructions;




                ////snack
                //string S2 = "triple fruit yogurt shake";
                textBox16.Text = CaloriesCounter.GetRecipe(S2, url, out string eee).title;
                textBox17.Text += CaloriesCounter.GetRecipe(S2, url, out string hh).ingredients;
                textBox18.Text += CaloriesCounter.GetRecipe(S2, url, out string ff).instructions;
            }
            else { MessageBox.Show(k, "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning); }




        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            _soundplayer.Play();
            this.Close();
        }

        //private void timer1_Tick(object sender, EventArgs e)
        //{
        //    //pbar.Value += 1;
        //    //pbar.Text = "please wait" + pbar.Value.ToString() + "%";
        //    //if (pbar.Value == 100)
        //    //{ timer1.Enabled = false; }
        //    if (progressBar1.Value<100)
        //    { progressBar1.Value +=1; }
        //    else { timer1.Stop(); }
        //}
    }
}
