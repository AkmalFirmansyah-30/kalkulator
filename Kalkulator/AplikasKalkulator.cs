/*
   Nama  : Akmal Firmansyah
   NIM   : 240202001
   Kelas : TI 2A
*/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kalkulator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e) { }
        private void number1_TextChanged(object sender, EventArgs e) { }
        private void number2_TextChanged(object sender, EventArgs e) { }
        private void result_TextChanged(object sender, EventArgs e) { }


        private void btn_tambah_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = Convert.ToDouble(number1.Text);
                double num2 = Convert.ToDouble(number2.Text);
                result.Text = (num1 + num2).ToString();
            }
            catch
            {
                MessageBox.Show("Harap masukkan angka yang valid!", "Error");
            }
        }

        private void btn_kurang_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = Convert.ToDouble(number1.Text);
                double num2 = Convert.ToDouble(number2.Text);
                result.Text = (num1 - num2).ToString();
            }
            catch
            {
                MessageBox.Show("Harap masukkan angka yang valid!", "Error");
            }
        }

        private void btn_kali_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = Convert.ToDouble(number1.Text);
                double num2 = Convert.ToDouble(number2.Text);
                result.Text = (num1 * num2).ToString();
            }
            catch
            {
                MessageBox.Show("Harap masukkan angka yang valid!", "Error");
            }
        }

        private void btn_bagi_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = Convert.ToDouble(number1.Text);
                double num2 = Convert.ToDouble(number2.Text);

                if (num2 == 0)
                {
                    MessageBox.Show("Tidak bisa membagi dengan angka nol!", "Error");
                }
                else
                {
                    result.Text = (num1 / num2).ToString();
                }
            }
            catch
            {
                MessageBox.Show("Harap masukkan angka yang valid!", "Error");
            }
        }

        private void btn_new_Click(object sender, EventArgs e)
        {
            number1.Clear();
            number2.Clear();
            result.Clear();

            number1.Focus();
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void number1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if ((e.KeyChar == ',' || e.KeyChar == '.') &&
                ((sender as TextBox).Text.IndexOf(',') > -1 || (sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void number2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if ((e.KeyChar == ',' || e.KeyChar == '.') &&
                ((sender as TextBox).Text.IndexOf(',') > -1 || (sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }
    }
}