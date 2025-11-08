using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Media;


namespace FitCheck_project
{
    public partial class Form3 : Form
    {
        SoundPlayer _soundplayer = new SoundPlayer(@"C:\Users\marwa\source\repos\FitCheck project\FitCheck project\Resources\mixkit-retro-game-notification-212.wav");

        public Form3()
        {
            InitializeComponent();
        }


    private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            timer1.Start();
            label1.Text = DateTime.Now.ToLongTimeString();
            label2.Text = DateTime.Now.ToLongDateString();
            totcal3.Text = Form2.passingtexttotcal;
            calbreakfast3.Text = Form2.passingtextcalbreakfast;
            callunch3.Text = Form2.passingtextcallunch;
            caldinner3.Text = Form2.passingtextcaldinner;
            calsnacks3.Text = Form2.passingtextcalsnacks;



           
         

        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToLongTimeString();
            timer1.Start();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void addbreakfast_Click(object sender, EventArgs e)
        {
            Form4 f4 = new Form4();
            f4.Show();
        }

        private void Calculate3_Click(object sender, EventArgs e)
        {
            _soundplayer.Play();
            if ((addfood.Text=="") || (System.Text.RegularExpressions.Regex.IsMatch(addportion1.Text, "[^0-9]")) || (addportion1.Text=="") || ((breakfastt.Checked==false)&& (Lunch.Checked==false)&& (Dinner.Checked==false)&& (Snacks.Checked==false))) { MessageBox.Show("Please enter all your information correctly", "FitCheck", MessageBoxButtons.OK); }
            else { 
            string breakfast = addfood.Text;
            float portion = float.Parse(addportion1.Text);
            string urll = "https://api.api-ninjas.com/v1/nutrition?query=";
            float answer1 = CaloriesCounter.GETCaloriesPerServingsize(breakfast, portion, urll,out string h);
            if (h!= null) { MessageBox.Show(h, "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning); }
          
            cal1.Text = Math.Round(answer1).ToString();
            totcal3.Text = (int.Parse(totcal3.Text) - int.Parse(cal1.Text)).ToString();
            if (breakfastt.Checked)
                { calbreakfast3.Text = (int.Parse(calbreakfast3.Text) - int.Parse(cal1.Text)).ToString(); }
            if (int.Parse(calbreakfast3.Text)<0)
                { MessageBox.Show("Choosing this item will make you exceed the calories needed for breakfast!", "FitCheck", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                calbreakfast3.ForeColor = Color.Red;
            }
            if (Lunch.Checked)
                { callunch3.Text = (int.Parse(callunch3.Text) - int.Parse(cal1.Text)).ToString(); }
            if (int.Parse(callunch3.Text)<0)
                 { MessageBox.Show("Choosing this item will make you exceed the calories needed for Lunch!", "FitCheck", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                callunch3.ForeColor = Color.Red; }
            if (Dinner.Checked)
                { caldinner3.Text = (int.Parse(caldinner3.Text) - int.Parse(cal1.Text)).ToString(); }
            if (int.Parse(caldinner3.Text)<0)
                { MessageBox.Show("Choosing this item will make you exceed the calories needed for Dinner!", "FitCheck", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                caldinner3.ForeColor = Color.Red; }
            if (Snacks.Checked)
                { calsnacks3.Text = (int.Parse(calsnacks3.Text) - int.Parse(cal1.Text)).ToString(); }
            if (int.Parse(calsnacks3.Text) < 0)
            { MessageBox.Show("Choosing this item will make you exceed the calories needed for Snacks!", "FitCheck", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                calsnacks3.ForeColor = Color.Red; }
                if (int.Parse(totcal3.Text) < 0)
                {
                    MessageBox.Show("Choosing this item will make you exceed the daily amount of calories needed!", "FitCheck", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    totcal3.ForeColor = Color.Red;
                }
            }
            }


        private void Clear_Click(object sender, EventArgs e)
        {
            _soundplayer.Play();
            addfood.Clear();
            addportion1.Clear();
            cal1.Clear();
            breakfastt.Checked = false;
            Lunch.Checked = false;
            Snacks.Checked = false;
            Dinner.Checked = false;
        }

        private void Add_Click(object sender, EventArgs e)
        {
            _soundplayer.Play();
            listBox1.Items.Add(addfood.Text);
        }

        private void Recipes_Click(object sender, EventArgs e)
        {
            _soundplayer.Play();
            Form4 f4 = new Form4();
            f4.Show();

          

        }

        private void button1_Click(object sender, EventArgs e)
        {
        }
       void Form3_Click(object sender, EventArgs e)
        {


            
            }
        

        

        private void button2_Click(object sender, EventArgs e)
        {
            _soundplayer.Play();
            Form5 f5 = new Form5();
            f5.Show();

        }

        private void materialSwitch1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void triviagame_Click(object sender, EventArgs e)
        {
            _soundplayer.Play();
            Form6 f6 = new Form6();
            f6.Show();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void reminders_Click(object sender, EventArgs e)
        {
            _soundplayer.Play();
            Label[] l = new Label[3];

            for (int i = 0; i < 3; i++)
            {
                l[i] = new Label();
                l[i].BackColor = Color.Thistle;
                l[i].ForeColor = Color.Navy;
                l[i].Size = new Size(200, 100);
                l[i].Font = new Font("arial", 10, FontStyle.Bold);
                l[i].Location = new Point(200 + 200 * i, 1300);

                panel1.Controls.Add(l[i]);
                l[i].Click += Form3_Click;

            }
            l[0].Text = "Stay hydrated!";
            l[1].Text = "Go for a walk!";
            l[2].Text = "Eat your fruits and veggies!";
        }

        private void Fitness_Click(object sender, EventArgs e)
        {
            _soundplayer.Play();
            string url = "https://api.api-ninjas.com/v1/quotes?category=";
            string Q1 = "fitness";
            
                if (CaloriesCounter.GetQuote(Q1, url, out string m) != null)

                {
                    string qu = CaloriesCounter.GetQuote(Q1, url, out string bb).quote;

                    MessageBox.Show(qu, Q1.ToUpper(), MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                }
            else { 
           
                 MessageBox.Show(m, "FitCheck", MessageBoxButtons.OK, MessageBoxIcon.Error); } 
        }

        private void Success_Click(object sender, EventArgs e)
        {
            _soundplayer.Play();
            string url = "https://api.api-ninjas.com/v1/quotes?category=";
            string Q2 = "success";
            if (CaloriesCounter.GetQuote(Q2, url, out string m) != null)
            {
                string qu = CaloriesCounter.GetQuote(Q2, url, out string hh).quote;
                MessageBox.Show(qu, Q2.ToUpper(), MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            }
            else
            { MessageBox.Show(m, "FitCheck", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Food_Click(object sender, EventArgs e)
        {
            _soundplayer.Play();
            string url = "https://api.api-ninjas.com/v1/quotes?category=";
            string Q3 = "Food";
            if (CaloriesCounter.GetQuote(Q3, url, out string m) != null)
            {
                string qu = CaloriesCounter.GetQuote(Q3, url, out string bb).quote;
                MessageBox.Show(qu, Q3.ToUpper(), MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            }
            else
            { MessageBox.Show(m, "FitCheck", MessageBoxButtons.OK, MessageBoxIcon.Error); }

        }
    }
    }

