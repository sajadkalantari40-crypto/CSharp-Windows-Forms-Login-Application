using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mmdkoni
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(openFileDialog1.ShowDialog()==DialogResult.OK)
            {
                pictureBox1.ImageLocation=openFileDialog1.FileName;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            {
                if (textBox1.Text == "sajad" && textBox2.Text == "1234" && radioButton1.Checked == true)
                {
                    MessageBox.Show("modir");
                }
                else if (textBox1.Text == "mmd" && textBox2.Text == "1234" && radioButton2.Checked == true)
                {
                    MessageBox.Show("moalem");
                }
                else if (textBox1.Text == "beni" && textBox2.Text == "1234" && radioButton3.Checked == true)
                {
                    MessageBox.Show("danesh amoz");
                }
                else
                {
                    MessageBox.Show("ramz eshtebahe");
                }

            }
        }
    }
}
