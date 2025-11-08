using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Media;


namespace FitCheck_project
{
    public partial class Form2 : Form
    { SoundPlayer win = new SoundPlayer(@"C:\Users\marwa\source\repos\FitCheck project\FitCheck project\Resources\mixkit-winning-notification-2018.wav");
        SoundPlayer gain = new SoundPlayer(@"C:\Users\marwa\source\repos\FitCheck project\FitCheck project\Resources\mixkit-losing-bleeps-2026.wav");
        SoundPlayer _soundplayer = new SoundPlayer(@"C:\Users\marwa\source\repos\FitCheck project\FitCheck project\Resources\mixkit-retro-game-notification-212.wav");
        public static string passingtexttotcal;
        public static string passingtextcalbreakfast;
        public static string passingtextcallunch;
        public static string passingtextcaldinner;
        public static string passingtextcalsnacks;


        public string FromXML_user = "";
        public string FromXML_pass = "";
        public string FromXML_weight = "";

        public Form2()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Calculate_Click(object sender, EventArgs e)
        {
            _soundplayer.Play();
            if ((this.textboxweight.Text == "") || (this.height.Text == "") || (this.age.Text == "") || ((female.Checked == false) && (male.Checked == false)) || ((Yes.Checked == false) && (No.Checked == false))) { MessageBox.Show("Please enter all your information", "FitCheck", MessageBoxButtons.OK); }
            else
            {
                float weight = float.Parse(this.textboxweight.Text);
                float height = float.Parse(this.height.Text);
                int age = int.Parse(this.age.Text);
                int xx, ex;
                if (female.Checked)
                {
                    xx = 1;//female
                }
                else { xx = 2; }//male
                if (Yes.Checked)
                { ex = 1; }//they exercise
                else { ex = 2; }//they don't exercise

                double totcalories = CaloriesCounter.Calories(weight, height, age, xx, ex);
                totcal2.Text = Math.Round(totcalories).ToString();
                calbreakfast2.Text = Math.Round(float.Parse(totcal2.Text) * 0.15).ToString();
                callunch2.Text = Math.Round(float.Parse(totcal2.Text) * 0.5).ToString();
                caldinner2.Text = Math.Round(float.Parse(totcal2.Text) * 0.15).ToString();
                calsnacks2.Text = Math.Round(float.Parse(totcal2.Text) * 0.2).ToString();




                var doc = XDocument.Load("C:/Users/marwa/source/repos/FitCheck project/FitCheck project/XMLFile1.xml");
                var selected_user = from x in doc.Descendants("ACCOUNT").Where
                                    (x => (string)x.Element("USERNAME") == Form1.passingusername.ToString())
                                    select new
                                    {
                                        XMLuser = x.Element("USERNAME").Value,
                                        XMLpass = x.Element("PASSWORD").Value,
                                        XMLweight = x.Element("FIRSTWEIGHT").Value,
                                       



                                    };
                foreach (var x in selected_user)
                {
                    FromXML_user = x.XMLuser;
                    FromXML_pass = x.XMLpass;
                    FromXML_weight = x.XMLweight;
                   

                }
                if (Form1.passingusername.ToString() == FromXML_user && Form1.passingpass.ToString() == FromXML_pass)
                {
                    if (int.Parse(FromXML_weight) > int.Parse(textboxweight.Text.ToString()))
                    {
                        int diff = int.Parse(FromXML_weight) - int.Parse(textboxweight.Text.ToString());
                        MessageBox.Show(" Congrats on your progress! You have lost " + diff + "kg", "Fitcheck", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        win.Play();
                    }




                    if (int.Parse(FromXML_weight) < int.Parse(textboxweight.Text.ToString()))
                    {
                        int diff = int.Parse(textboxweight.Text.ToString()) - int.Parse(FromXML_weight);
                        MessageBox.Show("Oups! You have gained " + diff+ "kg", "Fitcheck", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        gain.Play();
                    }
                    XmlDocument xdoc = new XmlDocument();
                    xdoc.Load("C:/Users/marwa/source/repos/FitCheck project/FitCheck project/XMLFile1.xml");
                    XmlNodeList elemList1 = xdoc.GetElementsByTagName("USERNAME");

                    for (int i = 0; i < elemList1.Count; i++)
                    {
                        if (elemList1[i].InnerText == FromXML_user)
                        {
                            XmlNode xmlnode = xdoc.DocumentElement.ChildNodes.Item(i);
                            xmlnode["FIRSTWEIGHT"].InnerText = textboxweight.Text;
                            xdoc.Save("C:/Users/marwa/source/repos/FitCheck project/FitCheck project/XMLFile1.xml");
                        }
                    }


                }
            }
        } 

        private void weight_TextChanged(object sender, EventArgs e)
        {
            if ((System.Text.RegularExpressions.Regex.IsMatch(textboxweight.Text, "[^0-9]")))
                {
                    MessageBox.Show("Please enter numbers", "FitCheck", MessageBoxButtons.OK);
                   
                }
            

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (System.Text.RegularExpressions.Regex.IsMatch(height.Text, "[^0-9]"))
            {
                MessageBox.Show("Please enter numbers", "FitCheck", MessageBoxButtons.OK);

            }

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

            if ( System.Text.RegularExpressions.Regex.IsMatch(age.Text, "[^0-9]"))
            {
                MessageBox.Show("Please enter numbers","FitCheck", MessageBoxButtons.OK);

            }
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {
           

        }

        private void next_Click(object sender, EventArgs e)
        {
            _soundplayer.Play();
            passingtexttotcal = totcal2.Text;
            passingtextcalbreakfast = calbreakfast2.Text;
            passingtextcallunch = callunch2.Text;
            passingtextcaldinner = caldinner2.Text;
            passingtextcalsnacks = calsnacks2.Text;
            Form3 f3 = new Form3();
            f3.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
