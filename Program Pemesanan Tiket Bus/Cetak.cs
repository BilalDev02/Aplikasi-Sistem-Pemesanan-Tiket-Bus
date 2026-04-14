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
    public partial class Cetak : Form
    {
        public Cetak()
        {
            InitializeComponent();
        }

        private void Cetak_Load(object sender, EventArgs e)
        {
            labelRincianNamaPemesan.Text = Data.NamaPemesan;
            dateTimePickerRincianTanggalPemesanan.Value = Data.TanggalPemesanan.Date;
            labelRincianNoTelepon.Text = Data.NomorTelepon;
            labelRincianKotaAsal.Text = Data.KotaAsal;
            labelRincianKotaTujuan.Text = Data.KotaTujuan;
            dateTimePickerRincianTanggalKeberangkatan.Value = Data.TanggalKeberangkatan.Date;
            labelRincianJamKeberangkatan.Text = Data.JamKeberangkatan;
            numericUpDownRincianJumlahPenumpang.Value = Data.JumlahPenumpang;
            textBoxRincianNomorKursi.Text = string.Join(",",Data.KursiBus);
            labelRincianTotalHarga.Text = $"Rp. {Data.HargaTotalTiket.ToString("N0")}";
            labelRincianMetodePembayaran.Text = Data.MetodePembayaran;
            labelNamaLayananPembayaran.Text = Data.NamaLayananPembayaran;
            labelRincianAkunPembayaran.Text = Data.AkunPembayaran;
            labelRincianTotalPembayaran.Text = $"Rp. {Data.JumlahBayar.ToString("N0")}";
        }
    }
}
