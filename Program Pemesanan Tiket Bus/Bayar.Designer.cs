namespace Program_Pemesanan_Tiket_Bus
{
    partial class Bayar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            groupBox1 = new GroupBox();
            groupBox3 = new GroupBox();
            label15 = new Label();
            textBoxBayarAkunEWallet = new TextBox();
            textBoxBayarNominalTransferEWallet = new TextBox();
            label16 = new Label();
            label17 = new Label();
            label18 = new Label();
            buttonBayarBayarEWallet = new Button();
            textBoxBayarEWallet = new TextBox();
            groupBox2 = new GroupBox();
            label14 = new Label();
            textBoxBayarNomorAkunBank = new TextBox();
            textBoxBayarNominalTransferTransfer = new TextBox();
            label13 = new Label();
            label11 = new Label();
            label12 = new Label();
            buttonBayarBayarTransfer = new Button();
            textBoxBayarBank = new TextBox();
            labelBayarNamaPemesan = new Label();
            labelBayarNomorTelepon = new Label();
            labelBayarJumlahPenumpang = new Label();
            labelBayarRincianRute = new Label();
            labelBayarJamKeberangkatan = new Label();
            labelBayarHargaSatuan = new Label();
            labelBayarHargaTotal = new Label();
            label25 = new Label();
            dateTimePickerBayarTanggalKeberangkatan = new DateTimePicker();
            buttonBayarUbahDetail = new Button();
            textBoxBayarKursiBus = new TextBox();
            label5 = new Label();
            buttonCloseAll = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkSeaGreen;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(1, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1259, 167);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Gambar_Bus;
            pictureBox1.Location = new Point(406, -50);
            pictureBox1.Margin = new Padding(4, 5, 4, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(454, 230);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            label1.ForeColor = Color.Cornsilk;
            label1.Location = new Point(27, 43);
            label1.Name = "label1";
            label1.Size = new Size(380, 60);
            label1.TabIndex = 1;
            label1.Text = "Pembayaran Tiket";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(99, 190);
            label2.Name = "label2";
            label2.Size = new Size(167, 30);
            label2.TabIndex = 1;
            label2.Text = "Nama Pemesan:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(66, 675);
            label3.Name = "label3";
            label3.Size = new Size(201, 30);
            label3.TabIndex = 2;
            label3.Text = "Harga Satuan Tiket:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(134, 257);
            label4.Name = "label4";
            label4.Size = new Size(130, 30);
            label4.TabIndex = 3;
            label4.Text = "No Telepon:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(63, 317);
            label6.Name = "label6";
            label6.Size = new Size(206, 30);
            label6.TabIndex = 5;
            label6.Text = "Jumlah Penumpang:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(127, 460);
            label7.Name = "label7";
            label7.Size = new Size(136, 30);
            label7.TabIndex = 4;
            label7.Text = "Rincian Rute:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(161, 390);
            label8.Name = "label8";
            label8.Size = new Size(105, 30);
            label8.TabIndex = 9;
            label8.Text = "Kursi Bus:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(24, 532);
            label9.Name = "label9";
            label9.Size = new Size(245, 30);
            label9.TabIndex = 8;
            label9.Text = "Tanggal Keberangkatan:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(60, 600);
            label10.Name = "label10";
            label10.Size = new Size(208, 30);
            label10.TabIndex = 7;
            label10.Text = "Jam Keberangkatan:";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.SeaGreen;
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.Cornsilk;
            groupBox1.Location = new Point(620, 190);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(601, 618);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Pilih Metode Pembayaran:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label15);
            groupBox3.Controls.Add(textBoxBayarAkunEWallet);
            groupBox3.Controls.Add(textBoxBayarNominalTransferEWallet);
            groupBox3.Controls.Add(label16);
            groupBox3.Controls.Add(label17);
            groupBox3.Controls.Add(label18);
            groupBox3.Controls.Add(buttonBayarBayarEWallet);
            groupBox3.Controls.Add(textBoxBayarEWallet);
            groupBox3.Location = new Point(6, 328);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(587, 283);
            groupBox3.TabIndex = 20;
            groupBox3.TabStop = false;
            groupBox3.Text = "E - Wallet";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.Location = new Point(266, 97);
            label15.Name = "label15";
            label15.Size = new Size(44, 30);
            label15.TabIndex = 19;
            label15.Text = "Rp.";
            // 
            // textBoxBayarAkunEWallet
            // 
            textBoxBayarAkunEWallet.Location = new Point(286, 157);
            textBoxBayarAkunEWallet.Name = "textBoxBayarAkunEWallet";
            textBoxBayarAkunEWallet.Size = new Size(295, 39);
            textBoxBayarAkunEWallet.TabIndex = 18;
            // 
            // textBoxBayarNominalTransferEWallet
            // 
            textBoxBayarNominalTransferEWallet.Location = new Point(314, 87);
            textBoxBayarNominalTransferEWallet.Name = "textBoxBayarNominalTransferEWallet";
            textBoxBayarNominalTransferEWallet.Size = new Size(265, 39);
            textBoxBayarNominalTransferEWallet.TabIndex = 17;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label16.Location = new Point(111, 162);
            label16.Name = "label16";
            label16.Size = new Size(153, 30);
            label16.TabIndex = 16;
            label16.Text = "Akun E-Wallet:";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label17.Location = new Point(83, 97);
            label17.Name = "label17";
            label17.Size = new Size(182, 30);
            label17.TabIndex = 15;
            label17.Text = "Nominal Transfer:";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label18.Location = new Point(6, 35);
            label18.Name = "label18";
            label18.Size = new Size(259, 30);
            label18.TabIndex = 12;
            label18.Text = "E-Wallet yang Digunakan:";
            // 
            // buttonBayarBayarEWallet
            // 
            buttonBayarBayarEWallet.BackColor = Color.DarkSeaGreen;
            buttonBayarBayarEWallet.ForeColor = Color.Cornsilk;
            buttonBayarBayarEWallet.Location = new Point(140, 218);
            buttonBayarBayarEWallet.Name = "buttonBayarBayarEWallet";
            buttonBayarBayarEWallet.Size = new Size(294, 57);
            buttonBayarBayarEWallet.TabIndex = 14;
            buttonBayarBayarEWallet.Text = "Bayar && Lihat Tiket";
            buttonBayarBayarEWallet.UseVisualStyleBackColor = false;
            buttonBayarBayarEWallet.Click += buttonBayarBayarEWallet_Click;
            // 
            // textBoxBayarEWallet
            // 
            textBoxBayarEWallet.Location = new Point(286, 35);
            textBoxBayarEWallet.Name = "textBoxBayarEWallet";
            textBoxBayarEWallet.Size = new Size(295, 39);
            textBoxBayarEWallet.TabIndex = 13;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label14);
            groupBox2.Controls.Add(textBoxBayarNomorAkunBank);
            groupBox2.Controls.Add(textBoxBayarNominalTransferTransfer);
            groupBox2.Controls.Add(label13);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(buttonBayarBayarTransfer);
            groupBox2.Controls.Add(textBoxBayarBank);
            groupBox2.Location = new Point(6, 38);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(587, 283);
            groupBox2.TabIndex = 15;
            groupBox2.TabStop = false;
            groupBox2.Text = "Transfer";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.Location = new Point(271, 97);
            label14.Name = "label14";
            label14.Size = new Size(44, 30);
            label14.TabIndex = 19;
            label14.Text = "Rp.";
            // 
            // textBoxBayarNomorAkunBank
            // 
            textBoxBayarNomorAkunBank.Location = new Point(286, 157);
            textBoxBayarNomorAkunBank.Name = "textBoxBayarNomorAkunBank";
            textBoxBayarNomorAkunBank.Size = new Size(295, 39);
            textBoxBayarNomorAkunBank.TabIndex = 18;
            // 
            // textBoxBayarNominalTransferTransfer
            // 
            textBoxBayarNominalTransferTransfer.Location = new Point(314, 87);
            textBoxBayarNominalTransferTransfer.Name = "textBoxBayarNominalTransferTransfer";
            textBoxBayarNominalTransferTransfer.Size = new Size(265, 39);
            textBoxBayarNominalTransferTransfer.TabIndex = 17;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(73, 163);
            label13.Name = "label13";
            label13.Size = new Size(195, 30);
            label13.TabIndex = 16;
            label13.Text = "Nomor Akun Bank:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(83, 97);
            label11.Name = "label11";
            label11.Size = new Size(182, 30);
            label11.TabIndex = 15;
            label11.Text = "Nominal Transfer:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(40, 37);
            label12.Name = "label12";
            label12.Size = new Size(226, 30);
            label12.TabIndex = 12;
            label12.Text = "Bank yang Digunakan:";
            // 
            // buttonBayarBayarTransfer
            // 
            buttonBayarBayarTransfer.BackColor = Color.DarkSeaGreen;
            buttonBayarBayarTransfer.ForeColor = Color.Cornsilk;
            buttonBayarBayarTransfer.Location = new Point(140, 218);
            buttonBayarBayarTransfer.Name = "buttonBayarBayarTransfer";
            buttonBayarBayarTransfer.Size = new Size(294, 57);
            buttonBayarBayarTransfer.TabIndex = 14;
            buttonBayarBayarTransfer.Text = "Bayar && Lihat Tiket";
            buttonBayarBayarTransfer.UseVisualStyleBackColor = false;
            buttonBayarBayarTransfer.Click += buttonBayarBayarTransfer_Click;
            // 
            // textBoxBayarBank
            // 
            textBoxBayarBank.Location = new Point(286, 30);
            textBoxBayarBank.Name = "textBoxBayarBank";
            textBoxBayarBank.Size = new Size(295, 39);
            textBoxBayarBank.TabIndex = 13;
            // 
            // labelBayarNamaPemesan
            // 
            labelBayarNamaPemesan.AutoSize = true;
            labelBayarNamaPemesan.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelBayarNamaPemesan.Location = new Point(274, 190);
            labelBayarNamaPemesan.Name = "labelBayarNamaPemesan";
            labelBayarNamaPemesan.Size = new Size(162, 30);
            labelBayarNamaPemesan.TabIndex = 12;
            labelBayarNamaPemesan.Text = "Nama Pemesan";
            // 
            // labelBayarNomorTelepon
            // 
            labelBayarNomorTelepon.AutoSize = true;
            labelBayarNomorTelepon.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelBayarNomorTelepon.Location = new Point(274, 257);
            labelBayarNomorTelepon.Name = "labelBayarNomorTelepon";
            labelBayarNomorTelepon.Size = new Size(218, 30);
            labelBayarNomorTelepon.TabIndex = 13;
            labelBayarNomorTelepon.Text = "+62 8XX-XXXX-XXXX";
            // 
            // labelBayarJumlahPenumpang
            // 
            labelBayarJumlahPenumpang.AutoSize = true;
            labelBayarJumlahPenumpang.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelBayarJumlahPenumpang.Location = new Point(274, 317);
            labelBayarJumlahPenumpang.Name = "labelBayarJumlahPenumpang";
            labelBayarJumlahPenumpang.Size = new Size(201, 30);
            labelBayarJumlahPenumpang.TabIndex = 14;
            labelBayarJumlahPenumpang.Text = "Jumlah Penumpang";
            // 
            // labelBayarRincianRute
            // 
            labelBayarRincianRute.AutoSize = true;
            labelBayarRincianRute.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelBayarRincianRute.Location = new Point(274, 460);
            labelBayarRincianRute.Name = "labelBayarRincianRute";
            labelBayarRincianRute.Size = new Size(235, 30);
            labelBayarRincianRute.TabIndex = 16;
            labelBayarRincianRute.Text = "Kota Asal - Kota Tujuan";
            // 
            // labelBayarJamKeberangkatan
            // 
            labelBayarJamKeberangkatan.AutoSize = true;
            labelBayarJamKeberangkatan.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelBayarJamKeberangkatan.Location = new Point(274, 600);
            labelBayarJamKeberangkatan.Name = "labelBayarJamKeberangkatan";
            labelBayarJamKeberangkatan.Size = new Size(203, 30);
            labelBayarJamKeberangkatan.TabIndex = 20;
            labelBayarJamKeberangkatan.Text = "Jam Keberangkatan";
            // 
            // labelBayarHargaSatuan
            // 
            labelBayarHargaSatuan.AutoSize = true;
            labelBayarHargaSatuan.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelBayarHargaSatuan.Location = new Point(274, 675);
            labelBayarHargaSatuan.Name = "labelBayarHargaSatuan";
            labelBayarHargaSatuan.Size = new Size(233, 30);
            labelBayarHargaSatuan.TabIndex = 21;
            labelBayarHargaSatuan.Text = "Rp. Harga Satuan Tiket";
            // 
            // labelBayarHargaTotal
            // 
            labelBayarHargaTotal.AutoSize = true;
            labelBayarHargaTotal.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelBayarHargaTotal.Location = new Point(273, 737);
            labelBayarHargaTotal.Name = "labelBayarHargaTotal";
            labelBayarHargaTotal.Size = new Size(214, 30);
            labelBayarHargaTotal.TabIndex = 23;
            labelBayarHargaTotal.Text = "Rp. Harga Total Tiket";
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label25.Location = new Point(81, 737);
            label25.Name = "label25";
            label25.Size = new Size(182, 30);
            label25.TabIndex = 22;
            label25.Text = "Harga Total Tiket:";
            // 
            // dateTimePickerBayarTanggalKeberangkatan
            // 
            dateTimePickerBayarTanggalKeberangkatan.Enabled = false;
            dateTimePickerBayarTanggalKeberangkatan.Location = new Point(274, 528);
            dateTimePickerBayarTanggalKeberangkatan.Margin = new Padding(4, 5, 4, 5);
            dateTimePickerBayarTanggalKeberangkatan.Name = "dateTimePickerBayarTanggalKeberangkatan";
            dateTimePickerBayarTanggalKeberangkatan.Size = new Size(284, 31);
            dateTimePickerBayarTanggalKeberangkatan.TabIndex = 24;
            // 
            // buttonBayarUbahDetail
            // 
            buttonBayarUbahDetail.BackColor = Color.DarkSeaGreen;
            buttonBayarUbahDetail.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonBayarUbahDetail.ForeColor = Color.Cornsilk;
            buttonBayarUbahDetail.Location = new Point(81, 805);
            buttonBayarUbahDetail.Margin = new Padding(4, 5, 4, 5);
            buttonBayarUbahDetail.Name = "buttonBayarUbahDetail";
            buttonBayarUbahDetail.Size = new Size(463, 100);
            buttonBayarUbahDetail.TabIndex = 26;
            buttonBayarUbahDetail.Text = "Ubah Detail Pemesanan";
            buttonBayarUbahDetail.UseVisualStyleBackColor = false;
            buttonBayarUbahDetail.Click += buttonBayarUbahDetail_Click;
            // 
            // textBoxBayarKursiBus
            // 
            textBoxBayarKursiBus.Location = new Point(274, 383);
            textBoxBayarKursiBus.Multiline = true;
            textBoxBayarKursiBus.Name = "textBoxBayarKursiBus";
            textBoxBayarKursiBus.ReadOnly = true;
            textBoxBayarKursiBus.ScrollBars = ScrollBars.Horizontal;
            textBoxBayarKursiBus.Size = new Size(265, 71);
            textBoxBayarKursiBus.TabIndex = 20;
            textBoxBayarKursiBus.WordWrap = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Baskerville Old Face", 22F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Cornsilk;
            label5.Location = new Point(880, 53);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(259, 50);
            label5.TabIndex = 3;
            label5.Text = "Grigoria Bus";
            // 
            // buttonCloseAll
            // 
            buttonCloseAll.BackColor = Color.Maroon;
            buttonCloseAll.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            buttonCloseAll.ForeColor = Color.WhiteSmoke;
            buttonCloseAll.Location = new Point(766, 829);
            buttonCloseAll.Name = "buttonCloseAll";
            buttonCloseAll.Size = new Size(283, 67);
            buttonCloseAll.TabIndex = 27;
            buttonCloseAll.Text = "Close All";
            buttonCloseAll.UseVisualStyleBackColor = false;
            buttonCloseAll.Click += buttonCloseAll_Click;
            // 
            // Bayar
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1246, 908);
            Controls.Add(buttonCloseAll);
            Controls.Add(textBoxBayarKursiBus);
            Controls.Add(buttonBayarUbahDetail);
            Controls.Add(dateTimePickerBayarTanggalKeberangkatan);
            Controls.Add(labelBayarHargaTotal);
            Controls.Add(label25);
            Controls.Add(labelBayarHargaSatuan);
            Controls.Add(labelBayarJamKeberangkatan);
            Controls.Add(labelBayarRincianRute);
            Controls.Add(labelBayarJumlahPenumpang);
            Controls.Add(labelBayarNomorTelepon);
            Controls.Add(labelBayarNamaPemesan);
            Controls.Add(groupBox1);
            Controls.Add(label8);
            Controls.Add(label9);
            Controls.Add(label10);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "Bayar";
            Text = "Bayar";
            Load += Bayar_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private GroupBox groupBox1;
        private Label label12;
        private GroupBox groupBox2;
        private Label label13;
        private Label label11;
        private Button buttonBayarBayarTransfer;
        private TextBox textBoxBayarBank;
        private TextBox textBoxBayarNomorAkunBank;
        private TextBox textBoxBayarNominalTransferTransfer;
        private GroupBox groupBox3;
        private Label label15;
        private TextBox textBoxBayarAkunEWallet;
        private TextBox textBoxBayarNominalTransferEWallet;
        private Label label16;
        private Label label17;
        private Label label18;
        private Button buttonBayarBayarEWallet;
        private TextBox textBoxBayarEWallet;
        private Label label14;
        private Label labelBayarNamaPemesan;
        private Label labelBayarNomorTelepon;
        private Label labelBayarJumlahPenumpang;
        private Label labelBayarRincianRute;
        private Label labelBayarJamKeberangkatan;
        private Label labelBayarHargaSatuan;
        private Label labelBayarHargaTotal;
        private Label label25;
        private DateTimePicker dateTimePickerBayarTanggalKeberangkatan;
        private PictureBox pictureBox1;
        private Button buttonBayarUbahDetail;
        private TextBox textBoxBayarKursiBus;
        private Label label5;
        private Button buttonCloseAll;
    }
}