using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Demo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "Sí";
            label2.Text = "Sí";
            label3.Text = "Sí";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            button1.Text = "No";
            button2.Text = "No";
            button3.Text = "No";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label1.Text = "A";
            label2.Text = "B";
            label3.Text = "C";

            button1.Text = "1";
            button2.Text = "2";
            button3.Text = "3";
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
