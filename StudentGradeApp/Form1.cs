using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentGradeApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double eng, math, sci, fil, his;

            if (stu_name.Text == "" ||
                !double.TryParse(English.Text, out eng) ||
                !double.TryParse(Math.Text, out math) ||
                !double.TryParse(Science.Text, out sci) ||
                !double.TryParse(Filipino.Text, out fil) ||
                !double.TryParse(History.Text, out his))
            {
                MessageBox.Show("Please enter valid input");
                return;
            }

            double average = (eng + math + sci + fil + his) / 5;
            string result = (average >= 75) ? "The student passed." : "The student failed.";

            labelP.Text = result + Environment.NewLine + "The average of " + stu_name.Text + " is " + average.ToString("F2") + ".";
        }
    }
}
