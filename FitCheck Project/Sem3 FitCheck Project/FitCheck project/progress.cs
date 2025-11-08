using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FitCheck_project
{
    public partial class progress : Form
    {
        public progress()
        {
            InitializeComponent();
        }

        private void progress_Load(object sender, EventArgs e)
        {
            timer1.Enabled = true;
           // progressBar1.ForeColor = Color.Thistle;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progressBar1.Increment(1);
            if (progressBar1.Value==100)
            { this.Close(); }
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }
    }
}
