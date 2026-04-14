using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Program_Pemesanan_Tiket_Bus
{
    public partial class Pesanan : Form
    {
        public Pesanan()
        {
            InitializeComponent();
        }

        private void Pesanan_Load(object sender, EventArgs e)
        {
            dateTimePickerTanggalPesan.Value = DateTime.Now;
            dateTimePickerTanggalPesan.Enabled = false;
        }

        private void buttonPesanTiket_Click(object sender, EventArgs e)
        {
            bool checkboxChecked = false;
            foreach (CheckBox cb in groupBoxKursiBus.Controls.OfType<CheckBox>())
            {
                if (cb.Checked)
                {
                    checkboxChecked = true;
                    break;
                }
            }

            int checkboxCheckedAmount = 0;
            foreach (CheckBox cb in groupBoxKursiBus.Controls.OfType<CheckBox>())
            {
                if (cb.Checked)
                {
                    checkboxCheckedAmount += 1;
                }
                else
                {
                    checkboxCheckedAmount += 0;
                }
            }

            if (string.IsNullOrWhiteSpace(textBoxNamaPemesan.Text) || 
                string.IsNullOrWhiteSpace(maskedTextBoxNomorTelepon.Text) ||
                numericUpDownJumlahPenumpang.Value <= 0 ||
                0 != numericUpDownJumlahPenumpang.Value % 1 ||
                null == comboBoxKotaAsal.SelectedItem ||
                null == comboBoxKotaTujuan.SelectedItem ||
                dateTimePickerTanggalKeberangkatan.Value < DateTime.Now.Date ||
                string.IsNullOrWhiteSpace(maskedTextBoxJamKeberangkatan.Text) ||
                !checkboxChecked)
            {
                MessageBox.Show("Harap Semua Field Yang Ada Untuk Diisi Secara Sesuai","Perhatian!");
            }
            else
            {
                Data.TanggalPemesanan = dateTimePickerTanggalPesan.Value;
                Data.NamaPemesan = textBoxNamaPemesan.Text.Trim();
                Data.NomorTelepon = maskedTextBoxNomorTelepon.Text.Trim();
                Data.JumlahPenumpang = Convert.ToInt32(numericUpDownJumlahPenumpang.Value);
                Data.KotaAsal = comboBoxKotaAsal.SelectedItem.ToString();
                Data.KotaTujuan = comboBoxKotaTujuan.SelectedItem.ToString();
                Data.TanggalKeberangkatan = dateTimePickerTanggalKeberangkatan.Value;
                Data.JamKeberangkatan = maskedTextBoxJamKeberangkatan.Text;
                int jarakKm = 0;
                switch ((Data.KotaAsal, Data.KotaTujuan))
                {
                    case ("Jakarta", "Jakarta"):
                    case ("Cirebon", "Cirebon"):
                    case ("Solo", "Solo"):
                    case ("Bandung", "Bandung"):
                    case ("Yogyakarta", "Yogyakarta"):
                        MessageBox.Show("Kota Asal dan Tujuan Anda Tidak Boleh Sama", "Perhatian!");
                        jarakKm = 0;
                        break;

                    case ("Jakarta", "Cirebon"):
                    case ("Cirebon", "Jakarta"):
                        jarakKm = 220;
                        break;

                    case ("Jakarta", "Solo"):
                    case ("Solo", "Jakarta"):
                        jarakKm = 570;
                        break;

                    case ("Jakarta", "Bandung"):
                    case ("Bandung", "Jakarta"):
                        jarakKm = 150;
                        break;

                    case ("Jakarta", "Yogyakarta"):
                    case ("Yogyakarta", "Jakarta"):
                        jarakKm = 560;
                        break;


                    case ("Cirebon", "Solo"):
                    case ("Solo", "Cirebon"):
                        jarakKm = 350;
                        break;

                    case ("Cirebon", "Bandung"):
                    case ("Bandung", "Cirebon"):
                        jarakKm = 130;
                        break;

                    case ("Cirebon", "Yogyakarta"):
                    case ("Yogyakarta", "Cirebon"):
                        jarakKm = 340;
                        break;

                    case ("Solo", "Bandung"):
                    case ("Bandung", "Solo"):
                        jarakKm = 400;
                        break;

                    case ("Solo", "Yogyakarta"):
                    case ("Yogyakarta", "Solo"):
                        jarakKm = 60;
                        break;

                    case ("Bandung", "Yogyakarta"):
                    case ("Yogyakarta", "Bandung"):
                        jarakKm = 390;
                        break;

                    default:
                        MessageBox.Show("Silahkan Pilih Kota Asal dan Tujuan Anda", "Perhatian!");
                        jarakKm = 0;
                        break;
                }

                Data.HargaTiket = jarakKm * 500;

                if (checkboxCheckedAmount != Data.JumlahPenumpang)
                {
                    MessageBox.Show("Harap Sesuaikan Jumlah Kursi " +
                        "yang Dichecklist Dengan Jumlah Penumpang", "Perhatian");
                }

                Data.KursiBus.Clear();
                foreach (CheckBox cb in groupBoxKursiBus.Controls.OfType<CheckBox>())
                {
                    if (cb.Checked)
                    {
                        Data.KursiBus.Add(cb.Text);
                    }
                }

                if (0 < Data.JumlahPenumpang && 0 < Data.HargaTiket )
                {
                    Data.HargaTotalTiket = Data.HargaTiket * Data.JumlahPenumpang;
                }
            }

            Bayar bayar = new Bayar(this);
            this.Hide();
            bayar.Show();
        }
    }
}
