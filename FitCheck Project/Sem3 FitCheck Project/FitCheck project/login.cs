using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Security.Cryptography;
using System.Media;

namespace FitCheck_project
{
  
    public partial class login : Form
    {
        SoundPlayer _soundplayer = new SoundPlayer(@"C:\Users\marwa\source\repos\FitCheck project\FitCheck project\Resources\mixkit-retro-game-notification-212.wav");
        public login()
        {
            InitializeComponent();
        }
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

        private void login_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            _soundplayer.Play();
            Form1 f1 = new Form1();
            f1.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _soundplayer.Play();
            XmlDocument xdoc = new XmlDocument();

            xdoc.Load("C:/Users/marwa/source/repos/FitCheck project/FitCheck project/XMLFile1.xml");
            XmlNode ACCOUNT = xdoc.CreateElement("ACCOUNT");

            XmlNode USERNAME = xdoc.CreateElement("USERNAME");
            XmlNode PASSWORD = xdoc.CreateElement("PASSWORD");
            XmlNode FIRSTWEIGHT = xdoc.CreateElement("FIRSTWEIGHT");


            XmlNodeList elemList1 = xdoc.GetElementsByTagName("USERNAME");
            int C = 0;
            for (int i = 0; i < elemList1.Count; i++)
            {
                if (elemList1[i].InnerText != textBox3.Text.ToString())
                {
                    C++;
                }
                else
                    i = elemList1.Count;


            }




            if (C == elemList1.Count)
            {
                USERNAME.InnerText = textBox3.Text.ToString();
                PASSWORD.InnerText = ComputeSha256Hash(textBox4.Text.ToString());
                FIRSTWEIGHT.InnerText = textBox5.Text;

                ACCOUNT.AppendChild(USERNAME);
                ACCOUNT.AppendChild(PASSWORD);
                ACCOUNT.AppendChild(FIRSTWEIGHT);

                xdoc.DocumentElement.AppendChild(ACCOUNT);
                if ((textBox3.Text == "") || (textBox4.Text == "") || (textBox5.Text == "") || (System.Text.RegularExpressions.Regex.IsMatch(textBox5.Text, "[^0-9]")))
                { MessageBox.Show("Please enter all your information correctly", "FitCheck", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                else { xdoc.Save("C:/Users/marwa/source/repos/FitCheck project/FitCheck project/XMLFile1.xml"); }
            }
            else
            {
                MessageBox.Show("Username already taken", "FitCheck", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            //if ((textBox3.Text=="") || (textBox4.Text=="")|| (textBox5.Text == "")|| (System.Text.RegularExpressions.Regex.IsMatch(textBox5.Text, "[^0-9]")))
            //    { MessageBox.Show("Please enter all your information correctly", "FitCheck", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        





















        //USERNAME.InnerText = textBox3.Text.ToString();
        //PASSWORD.InnerText = ComputeSha256Hash(textBox4.Text.ToString());
        //ACCOUNT.AppendChild(USERNAME);
        //ACCOUNT.AppendChild(PASSWORD);
        //xdoc.DocumentElement.AppendChild(ACCOUNT);

        //xdoc.Save("C:/Users/marwa/source/repos/FitCheck project/FitCheck project/XMLFile1.xml");
    }
    }
}
