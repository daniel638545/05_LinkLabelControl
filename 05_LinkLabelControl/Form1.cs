using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace _05_LinkLabelControl
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void MyLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("https://wp.pl");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 object1 = new Form2();
            object1.Show();
            // nie mozesz nazwac objektu: object!!!!
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.MyLink.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
        }
    }
}
