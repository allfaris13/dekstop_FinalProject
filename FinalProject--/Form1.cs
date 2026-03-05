using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject__
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Pastikan Register yang tampil pertama kali
            registerControll1.BringToFront();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void buttonR_Click(object sender, EventArgs e)
        {
            registerControll1.BringToFront();
        }

        private void buttonL_Click(object sender, EventArgs e)
        {
            loginControll1.BringToFront();
        }

        private void loginControll1_Load(object sender, EventArgs e)
        {

        }

        // METHOD BARU UNTUK PINDAH CONTROL
        public void ShowLogin()
        {
            loginControll1.BringToFront();
        }

        public void ShowRegister()
        {
            registerControll1.BringToFront();
        }
    }
}