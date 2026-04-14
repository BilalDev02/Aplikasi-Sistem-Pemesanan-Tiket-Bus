using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Program_Pemesanan_Tiket_Bus
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(textBoxUsername.Text) ||
                string.IsNullOrWhiteSpace(textBoxPassword.Text))
            {
                MessageBox.Show("Mohon Isi Semua Field Yang Ada!", "Perhatian!");
                return;
            }
            else
            {
                Data.LoginUsername = textBoxUsername.Text;
                Data.LoginPassword = textBoxPassword.Text;

                if (Data.LoginUsername != "admin" || Data.LoginPassword != "12345")
                {
                    MessageBox.Show("Harap Masukkan Value yang Benar!", "Perhatian");
                }
                else
                {
                    Pesanan pesanan = new Pesanan();
                    this.Hide();
                    pesanan.Show();
                }

                    
            }
        }

    }
}
