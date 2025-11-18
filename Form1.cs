using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace appTinhSHCN
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int dienTich;
            dienTich=int.Parse(txtNhapR.Text)*int.Parse(txtNhapD.Text);
            lblKetqua.Text = "Diện tích hình chữ nhật là : " + txtNhapR.Text + " * " + txtNhapD.Text +" = "+ dienTich + " ";
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnChuVi_Click(object sender, EventArgs e)
        {
            int ChuVi;
            ChuVi = (int.Parse(txtNhapD.Text) * int.Parse(txtNhapR.Text))*2;
            lblKetqua.Text = "Chu vi hình chữ nhật là : ("+txtNhapR.Text +" + "+ txtNhapD.Text+") * 2 = " + ChuVi + " ";
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }//dđ
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtNhapD.Text = " ";
            txtNhapR.Text = " ";
            lblKetqua.Text = " ";
        }
    }
}
