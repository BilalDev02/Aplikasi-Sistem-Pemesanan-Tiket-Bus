using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program_Pemesanan_Tiket_Bus
{
    public static class Data
    {
        public static string LoginUsername { get; set; }
        public static string LoginPassword { get; set; }
        public static DateTime TanggalPemesanan { get; set; }
        public static string NamaPemesan { get; set; }
        public static string NomorTelepon { get; set; }
        public static int JumlahPenumpang { get; set; }
        public static string KotaAsal { get; set; }
        public static string KotaTujuan { get; set; }
        public static DateTime TanggalKeberangkatan { get; set; }
        public static string JamKeberangkatan { get; set; }
        public static List<String> KursiBus = new List<string>();
        public static int HargaTiket { get; set; }
        public static int HargaTotalTiket { get; set; }
        public static string MetodePembayaran { get; set; }
        public static string NamaLayananPembayaran { get; set; }
        public static string AkunPembayaran { get; set; }
        public static int JumlahBayar { get; set; }

    }
}
