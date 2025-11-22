using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laba_16
{
    public partial class Form1 : Form
    {
        private bool risuem = false;
        private Bitmap kartaIzobrazheniya;
        private Graphics graphics;
        private Pen kist = new Pen(Color.Black, 3);
        private Point predidushayaTochka;

        public Form1()
        {
            InitializeComponent();
            kartaIzobrazheniya = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            graphics = Graphics.FromImage(kartaIzobrazheniya);
            graphics.Clear(Color.White);
            pictureBox1.Image = kartaIzobrazheniya;
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
        }

        private void MenuNew_Click(object sender, EventArgs e)
        {
            graphics.Clear(Color.White);
            pictureBox1.Refresh();
        }

        private void MenuColor_Click(object sender, EventArgs e)
        {
            ColorDialog dialogCveta = new ColorDialog();
            if (dialogCveta.ShowDialog() == DialogResult.OK)
            {
                kist.Color = dialogCveta.Color;
            }
        }

        private void MenuAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Салалыкина Олеся и Дунюшкин Никита ИСП-233");
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                risuem = true;
                predidushayaTochka = e.Location;
            }
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (risuem && e.Button == MouseButtons.Left)
            {
                graphics.DrawLine(kist, predidushayaTochka, e.Location);
                predidushayaTochka = e.Location;
                pictureBox1.Refresh();
            }
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                risuem = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            graphics.Clear(Color.White);
            pictureBox1.Refresh();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ColorDialog dialogCveta = new ColorDialog();

            if (dialogCveta.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.BackColor = dialogCveta.Color;
                graphics.Clear(dialogCveta.Color);
                pictureBox1.Refresh();
            }
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            kist.Width = trackBar1.Value;
        }

        private void btrnsave_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "JPG(*.JPG)|*.jpg|PNG(*.PNG)|*.png";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                kartaIzobrazheniya.Save(saveFileDialog1.FileName);
            }
        }
    }
}