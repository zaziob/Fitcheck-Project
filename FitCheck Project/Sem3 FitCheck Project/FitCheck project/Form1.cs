using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.IO;
using System.Xml.Linq;
using System.Security.Cryptography;
using System.Media;

namespace FitCheck_project
{
    public partial class Form1 : Form
    {
        public static string passingusername;
        public static string passingpass;

        SoundPlayer _soundplayer = new SoundPlayer(@"C:\Users\marwa\source\repos\FitCheck project\FitCheck project\Resources\mixkit-retro-game-notification-212.wav");
        public Form1()
        {
            InitializeComponent();
        }
        public string FromXML_user = "";
        public string FromXML_pass = "";

        static string ComputeSha256Hash(string rawData)
        {
            // Create a SHA256   
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // ComputeHash - returns byte array  
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                // Convert byte array to a string   
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

            private void button2_Click(object sender, EventArgs e)
        {
            _soundplayer.Play();
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _soundplayer.Play();
            var doc = XDocument.Load("C:/Users/marwa/source/repos/FitCheck project/FitCheck project/XMLFile1.xml");
            var selected_user = from x in doc.Descendants("ACCOUNT").Where
                                (x => (string)x.Element("USERNAME") == textBox1.Text.ToString())
                                select new
                                {
                                    XMLuser = x.Element("USERNAME").Value,
                                    XMLpass = x.Element("PASSWORD").Value,


                                };
            foreach (var x in selected_user)
            {
                FromXML_user = x.XMLuser;
                FromXML_pass = x.XMLpass;
            }


            if (textBox1.Text.ToString() == FromXML_user)
            {
                if (ComputeSha256Hash(textBox2.Text.ToString()) == FromXML_pass)
                {
                    passingusername = textBox1.Text.ToString();
                    passingpass = ComputeSha256Hash(textBox2.Text.ToString());
                    MessageBox.Show("Welcome To Our App","FitCheck", MessageBoxButtons.OK);
                    Form2 fr2 = new Form2();
                    fr2.Show();
                    textBox1.Clear();
                    textBox2.Clear();

                }

                else
                {
                    MessageBox.Show("Check your password", "FitCheck", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox2.Clear();

                }


            }
            else
            {
                MessageBox.Show("Check your username", "FitCheck", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Clear();
            }




        }






    

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            login log = new login();
            log.Show();
            _soundplayer.Play();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text = CaloriesCounter.Undo(textBox1.Text);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox2.Text = CaloriesCounter.Undo(textBox2.Text);
        }
    }
}
