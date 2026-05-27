using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace laba10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void LoadImageToPictureBox(PictureBox pb, string imageName)
        {
          
            string fullPath = Path.Combine(Application.StartupPath, imageName);

            if (File.Exists(fullPath))
            {
                if (pb.Image != null) pb.Image.Dispose();
                pb.Image = Image.FromFile(fullPath);
            }
            else
            {
                MessageBox.Show($"Файл изображения '{imageName}' не найден в папке запуска приложения!",
                                "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedIndex)
            {
                case 0: LoadImageToPictureBox(pictureBox1, "1.jpg"); break;
                case 1: LoadImageToPictureBox(pictureBox1, "2.jpg"); break;
                case 2: LoadImageToPictureBox(pictureBox1, "3.jpg"); break;
                case 3: LoadImageToPictureBox(pictureBox1, "4.jpg"); break;
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (listBox1.SelectedIndex)
            {
                case 0: LoadImageToPictureBox(pictureBox2, "1.jpg"); break;
                case 1: LoadImageToPictureBox(pictureBox2, "2.jpg"); break;
                case 2: LoadImageToPictureBox(pictureBox2, "3.jpg"); break;
                case 3: LoadImageToPictureBox(pictureBox2, "4.jpg"); break;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 2;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked) LoadImageToPictureBox(pictureBox3, "1.jpg");
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked) LoadImageToPictureBox(pictureBox3, "2.jpg");
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked) LoadImageToPictureBox(pictureBox3, "3.jpg");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 3;
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            int value = Convert.ToInt32(numericUpDown1.Value);

            switch (value)
            {
                case 1: LoadImageToPictureBox(pictureBox4, "1.jpg"); break;
                case 2: LoadImageToPictureBox(pictureBox4, "2.jpg"); break;
                case 3: LoadImageToPictureBox(pictureBox4, "3.jpg"); break;
                case 4: LoadImageToPictureBox(pictureBox4, "4.jpg"); break;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 2;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
