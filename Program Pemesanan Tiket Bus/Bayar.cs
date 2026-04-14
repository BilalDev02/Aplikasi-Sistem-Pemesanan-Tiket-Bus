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
    public partial class Bayar : Form
    {
        private Pesanan _previousForm;

        public Bayar(Pesanan previousForm)
        {
            InitializeComponent();
            _previousForm = previousForm;
        }

        public Bayar()
        {
            InitializeComponent();
        }

        private void Bayar_Load(object sender, EventArgs e)
        {
            labelBayarNamaPemesan.Text = Data.NamaPemesan;
            labelBayarNomorTelepon.Text = Data.NomorTelepon;
            labelBayarJumlahPenumpang.Text = Data.JumlahPenumpang.ToString("D");
            textBoxBayarKursiBus.Text = string.Join(",",Data.KursiBus);
            labelBayarRincianRute.Text = $"{Data.KotaAsal} - {Data.KotaTujuan}";
            dateTimePickerBayarTanggalKeberangkatan.Value = Data.TanggalKeberangkatan.Date;
            labelBayarJamKeberangkatan.Text = Data.JamKeberangkatan;
            labelBayarHargaSatuan.Text = $"Rp. {Data.HargaTiket.ToString("N0")}";
            labelBayarHargaTotal.Text = $"Rp. {Data.HargaTotalTiket.ToString("N0")}";
        }
        private void buttonBayarUbahDetail_Click(object sender, EventArgs e)
        {
            _previousForm.Show();
            this.Close();
        }

        private void buttonBayarBayarTransfer_Click(object sender, EventArgs e)
        {
            Data.MetodePembayaran = "Transfer";
            Data.NamaLayananPembayaran = textBoxBayarBank.Text.Trim();
            Data.JumlahBayar = Convert.ToInt32(textBoxBayarNominalTransferTransfer.Text.Trim());
            if (Data.JumlahBayar != Data.HargaTotalTiket)
            {
                MessageBox.Show("Sesuaikan Nominal Persis Dengan Harga Total!", "Perhatian!");
            }
            Data.AkunPembayaran = textBoxBayarNomorAkunBank.Text.Trim();
            Cetak cetak = new Cetak();
            cetak.Show();
        }

        private void buttonBayarBayarEWallet_Click(object sender, EventArgs e)
        {
            Data.MetodePembayaran = "E-Wallet";
            Data.NamaLayananPembayaran = textBoxBayarEWallet.Text.Trim();
            Data.JumlahBayar = Convert.ToInt32(textBoxBayarNominalTransferEWallet.Text.Trim());
            if (Data.JumlahBayar != Data.HargaTotalTiket)
            {
                MessageBox.Show("Sesuaikan Nominal Persis Dengan Harga Total!", "Perhatian!");
            }
            Data.AkunPembayaran = textBoxBayarAkunEWallet.Text;
            Cetak cetak = new Cetak();
            cetak.Show();
        }

        private void buttonCloseAll_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
