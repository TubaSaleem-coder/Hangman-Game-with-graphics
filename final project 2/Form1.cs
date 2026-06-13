using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace final_project_2
{

    public partial class Form1 : Form
    {
        public static int GlobalScore = 0;
        public Form1()
        {
            InitializeComponent();
            IsMdiContainer = true;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
        }
        private void hardToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Form4 f = new Form4();
            f.MdiParent = this;
            f.Show();
        }
        private void easyToolStripMenuItem_Click_1(object sender, EventArgs e)
        {         
            Form2 f = new Form2();
            f.MdiParent = this;
            f.Show();
        }


        private void mediumToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Form3 f = new Form3();
            f.MdiParent = this;
            f.Show();
        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}