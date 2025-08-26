namespace Depo_Uygulaması
{
    partial class Depo_Yönetimi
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
            this.components = new System.ComponentModel.Container();
            this.Txtid = new System.Windows.Forms.TextBox();
            this.TxtAd = new System.Windows.Forms.TextBox();
            this.BtnEkle = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.ürünİşlemlerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripTextBox1 = new System.Windows.Forms.ToolStripTextBox();
            this.finansalİşlemlerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.TxtToplamUrunAdeti = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.MskUrunHasat = new System.Windows.Forms.MaskedTextBox();
            this.MskUrunEkilme = new System.Windows.Forms.MaskedTextBox();
            this.MskUrunSatisFiyati = new System.Windows.Forms.MaskedTextBox();
            this.MskUrunAlisFiyati = new System.Windows.Forms.MaskedTextBox();
            this.TxtEkilmisUrunAdeti = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.BtnTemizle = new System.Windows.Forms.Button();
            this.BtnSilme = new System.Windows.Forms.Button();
            this.BtnGuncelleme = new System.Windows.Forms.Button();
            this.BtnListeleme = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.urunidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.urunAdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toplamUrunAdetDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ekilmisUrunAdetDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.urunAlisFiyatiAdetDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.urunSatisFiyatiAdetDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.urunEkilmeTarihiDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tahminiHasatZamaniDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tblDepoUygulamasıBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.depoUygulamasiVeriTabaniDataSet4 = new Depo_Uygulaması.DepoUygulamasiVeriTabaniDataSet4();
            this.tbl_DepoUygulamasıTableAdapter = new Depo_Uygulaması.DepoUygulamasiVeriTabaniDataSet4TableAdapters.Tbl_DepoUygulamasıTableAdapter();
            this.menuStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblDepoUygulamasıBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.depoUygulamasiVeriTabaniDataSet4)).BeginInit();
            this.SuspendLayout();
            // 
            // Txtid
            // 
            this.Txtid.Location = new System.Drawing.Point(192, 21);
            this.Txtid.Name = "Txtid";
            this.Txtid.Size = new System.Drawing.Size(119, 29);
            this.Txtid.TabIndex = 1;
            // 
            // TxtAd
            // 
            this.TxtAd.Location = new System.Drawing.Point(192, 72);
            this.TxtAd.Name = "TxtAd";
            this.TxtAd.Size = new System.Drawing.Size(119, 29);
            this.TxtAd.TabIndex = 3;
            // 
            // BtnEkle
            // 
            this.BtnEkle.Location = new System.Drawing.Point(24, 21);
            this.BtnEkle.Name = "BtnEkle";
            this.BtnEkle.Size = new System.Drawing.Size(96, 29);
            this.BtnEkle.TabIndex = 4;
            this.BtnEkle.Text = "Ekle";
            this.BtnEkle.UseVisualStyleBackColor = true;
            this.BtnEkle.Click += new System.EventHandler(this.BtnEkle_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ürünİşlemlerToolStripMenuItem,
            this.toolStripTextBox1,
            this.finansalİşlemlerToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(919, 27);
            this.menuStrip1.TabIndex = 6;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // ürünİşlemlerToolStripMenuItem
            // 
            this.ürünİşlemlerToolStripMenuItem.Name = "ürünİşlemlerToolStripMenuItem";
            this.ürünİşlemlerToolStripMenuItem.Size = new System.Drawing.Size(89, 23);
            this.ürünİşlemlerToolStripMenuItem.Text = "Ürün İşlemler";
            // 
            // toolStripTextBox1
            // 
            this.toolStripTextBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.toolStripTextBox1.Name = "toolStripTextBox1";
            this.toolStripTextBox1.Size = new System.Drawing.Size(100, 23);
            this.toolStripTextBox1.Text = "Ürün Ara";
            this.toolStripTextBox1.Click += new System.EventHandler(this.toolStripTextBox1_Click);
            // 
            // finansalİşlemlerToolStripMenuItem
            // 
            this.finansalİşlemlerToolStripMenuItem.Name = "finansalİşlemlerToolStripMenuItem";
            this.finansalİşlemlerToolStripMenuItem.Size = new System.Drawing.Size(106, 23);
            this.finansalİşlemlerToolStripMenuItem.Text = "Finansal İşlemler";
            this.finansalİşlemlerToolStripMenuItem.Click += new System.EventHandler(this.finansalİşlemlerToolStripMenuItem_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(80, 24);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 24);
            this.label3.TabIndex = 7;
            this.label3.Text = "Ürün Kodu:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(97, 75);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(89, 24);
            this.label5.TabIndex = 9;
            this.label5.Text = "Ürün Adı:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(401, 128);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(170, 24);
            this.label6.TabIndex = 10;
            this.label6.Text = "Ürün Ekilme Tarihi:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(368, 177);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(203, 24);
            this.label7.TabIndex = 11;
            this.label7.Text = "Tahmini Hasat Zamanı:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(432, 24);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(139, 24);
            this.label8.TabIndex = 12;
            this.label8.Text = "Ürün Alış Fiyatı:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(423, 75);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(148, 24);
            this.label9.TabIndex = 13;
            this.label9.Text = "Ürün Satış Fiyatı:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(13, 126);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(173, 24);
            this.label13.TabIndex = 19;
            this.label13.Text = "Toplam Ürün Adeti:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(18, 177);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(168, 24);
            this.label14.TabIndex = 20;
            this.label14.Text = "Ekilmiş Ürün Adeti:";
            // 
            // TxtToplamUrunAdeti
            // 
            this.TxtToplamUrunAdeti.Location = new System.Drawing.Point(192, 125);
            this.TxtToplamUrunAdeti.Name = "TxtToplamUrunAdeti";
            this.TxtToplamUrunAdeti.Size = new System.Drawing.Size(119, 29);
            this.TxtToplamUrunAdeti.TabIndex = 21;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.MskUrunHasat);
            this.groupBox1.Controls.Add(this.MskUrunEkilme);
            this.groupBox1.Controls.Add(this.MskUrunSatisFiyati);
            this.groupBox1.Controls.Add(this.MskUrunAlisFiyati);
            this.groupBox1.Controls.Add(this.TxtEkilmisUrunAdeti);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.TxtToplamUrunAdeti);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.Txtid);
            this.groupBox1.Controls.Add(this.TxtAd);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Location = new System.Drawing.Point(12, 30);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(746, 218);
            this.groupBox1.TabIndex = 22;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Ürün Bilgileri";
            // 
            // MskUrunHasat
            // 
            this.MskUrunHasat.Location = new System.Drawing.Point(577, 174);
            this.MskUrunHasat.Mask = "00/00/0000";
            this.MskUrunHasat.Name = "MskUrunHasat";
            this.MskUrunHasat.Size = new System.Drawing.Size(117, 29);
            this.MskUrunHasat.TabIndex = 28;
            this.MskUrunHasat.ValidatingType = typeof(System.DateTime);
            // 
            // MskUrunEkilme
            // 
            this.MskUrunEkilme.Location = new System.Drawing.Point(577, 125);
            this.MskUrunEkilme.Mask = "00/00/0000";
            this.MskUrunEkilme.Name = "MskUrunEkilme";
            this.MskUrunEkilme.Size = new System.Drawing.Size(117, 29);
            this.MskUrunEkilme.TabIndex = 27;
            this.MskUrunEkilme.ValidatingType = typeof(System.DateTime);
            // 
            // MskUrunSatisFiyati
            // 
            this.MskUrunSatisFiyati.Location = new System.Drawing.Point(577, 72);
            this.MskUrunSatisFiyati.Mask = "00000";
            this.MskUrunSatisFiyati.Name = "MskUrunSatisFiyati";
            this.MskUrunSatisFiyati.Size = new System.Drawing.Size(119, 29);
            this.MskUrunSatisFiyati.TabIndex = 26;
            this.MskUrunSatisFiyati.ValidatingType = typeof(int);
            // 
            // MskUrunAlisFiyati
            // 
            this.MskUrunAlisFiyati.Location = new System.Drawing.Point(577, 21);
            this.MskUrunAlisFiyati.Mask = "00000";
            this.MskUrunAlisFiyati.Name = "MskUrunAlisFiyati";
            this.MskUrunAlisFiyati.Size = new System.Drawing.Size(119, 29);
            this.MskUrunAlisFiyati.TabIndex = 25;
            this.MskUrunAlisFiyati.ValidatingType = typeof(int);
            // 
            // TxtEkilmisUrunAdeti
            // 
            this.TxtEkilmisUrunAdeti.Location = new System.Drawing.Point(192, 174);
            this.TxtEkilmisUrunAdeti.Name = "TxtEkilmisUrunAdeti";
            this.TxtEkilmisUrunAdeti.Size = new System.Drawing.Size(119, 29);
            this.TxtEkilmisUrunAdeti.TabIndex = 24;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.BtnTemizle);
            this.groupBox2.Controls.Add(this.BtnSilme);
            this.groupBox2.Controls.Add(this.BtnGuncelleme);
            this.groupBox2.Controls.Add(this.BtnListeleme);
            this.groupBox2.Controls.Add(this.BtnEkle);
            this.groupBox2.Location = new System.Drawing.Point(764, 30);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(143, 218);
            this.groupBox2.TabIndex = 23;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "İşlemler";
            // 
            // BtnTemizle
            // 
            this.BtnTemizle.Location = new System.Drawing.Point(24, 169);
            this.BtnTemizle.Name = "BtnTemizle";
            this.BtnTemizle.Size = new System.Drawing.Size(96, 29);
            this.BtnTemizle.TabIndex = 26;
            this.BtnTemizle.Text = "Temizle";
            this.BtnTemizle.UseVisualStyleBackColor = true;
            this.BtnTemizle.Click += new System.EventHandler(this.BtnTemizle_Click);
            // 
            // BtnSilme
            // 
            this.BtnSilme.Location = new System.Drawing.Point(24, 132);
            this.BtnSilme.Name = "BtnSilme";
            this.BtnSilme.Size = new System.Drawing.Size(96, 29);
            this.BtnSilme.TabIndex = 25;
            this.BtnSilme.Text = "Silme";
            this.BtnSilme.UseVisualStyleBackColor = true;
            this.BtnSilme.Click += new System.EventHandler(this.BtnSilme_Click);
            // 
            // BtnGuncelleme
            // 
            this.BtnGuncelleme.Location = new System.Drawing.Point(24, 95);
            this.BtnGuncelleme.Name = "BtnGuncelleme";
            this.BtnGuncelleme.Size = new System.Drawing.Size(96, 29);
            this.BtnGuncelleme.TabIndex = 6;
            this.BtnGuncelleme.Text = "Güncelleme";
            this.BtnGuncelleme.UseVisualStyleBackColor = true;
            this.BtnGuncelleme.Click += new System.EventHandler(this.BtnGuncelleme_Click);
            // 
            // BtnListeleme
            // 
            this.BtnListeleme.Location = new System.Drawing.Point(24, 58);
            this.BtnListeleme.Name = "BtnListeleme";
            this.BtnListeleme.Size = new System.Drawing.Size(96, 29);
            this.BtnListeleme.TabIndex = 5;
            this.BtnListeleme.Text = "Listele";
            this.BtnListeleme.UseVisualStyleBackColor = true;
            this.BtnListeleme.Click += new System.EventHandler(this.BtnListeleme_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dataGridView1);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox3.Location = new System.Drawing.Point(12, 254);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(895, 325);
            this.groupBox3.TabIndex = 24;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Ürünler";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.urunidDataGridViewTextBoxColumn,
            this.urunAdDataGridViewTextBoxColumn,
            this.toplamUrunAdetDataGridViewTextBoxColumn,
            this.ekilmisUrunAdetDataGridViewTextBoxColumn,
            this.urunAlisFiyatiAdetDataGridViewTextBoxColumn,
            this.urunSatisFiyatiAdetDataGridViewTextBoxColumn,
            this.urunEkilmeTarihiDataGridViewTextBoxColumn,
            this.tahminiHasatZamaniDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tblDepoUygulamasıBindingSource;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(3, 18);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(889, 304);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // urunidDataGridViewTextBoxColumn
            // 
            this.urunidDataGridViewTextBoxColumn.DataPropertyName = "Urunid";
            this.urunidDataGridViewTextBoxColumn.HeaderText = "Urunid";
            this.urunidDataGridViewTextBoxColumn.Name = "urunidDataGridViewTextBoxColumn";
            this.urunidDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // urunAdDataGridViewTextBoxColumn
            // 
            this.urunAdDataGridViewTextBoxColumn.DataPropertyName = "UrunAd";
            this.urunAdDataGridViewTextBoxColumn.HeaderText = "UrunAd";
            this.urunAdDataGridViewTextBoxColumn.Name = "urunAdDataGridViewTextBoxColumn";
            // 
            // toplamUrunAdetDataGridViewTextBoxColumn
            // 
            this.toplamUrunAdetDataGridViewTextBoxColumn.DataPropertyName = "ToplamUrunAdet";
            this.toplamUrunAdetDataGridViewTextBoxColumn.HeaderText = "ToplamUrunAdet";
            this.toplamUrunAdetDataGridViewTextBoxColumn.Name = "toplamUrunAdetDataGridViewTextBoxColumn";
            // 
            // ekilmisUrunAdetDataGridViewTextBoxColumn
            // 
            this.ekilmisUrunAdetDataGridViewTextBoxColumn.DataPropertyName = "EkilmisUrunAdet";
            this.ekilmisUrunAdetDataGridViewTextBoxColumn.HeaderText = "EkilmisUrunAdet";
            this.ekilmisUrunAdetDataGridViewTextBoxColumn.Name = "ekilmisUrunAdetDataGridViewTextBoxColumn";
            // 
            // urunAlisFiyatiAdetDataGridViewTextBoxColumn
            // 
            this.urunAlisFiyatiAdetDataGridViewTextBoxColumn.DataPropertyName = "UrunAlisFiyatiAdet";
            this.urunAlisFiyatiAdetDataGridViewTextBoxColumn.HeaderText = "UrunAlisFiyatiAdet";
            this.urunAlisFiyatiAdetDataGridViewTextBoxColumn.Name = "urunAlisFiyatiAdetDataGridViewTextBoxColumn";
            // 
            // urunSatisFiyatiAdetDataGridViewTextBoxColumn
            // 
            this.urunSatisFiyatiAdetDataGridViewTextBoxColumn.DataPropertyName = "UrunSatisFiyatiAdet";
            this.urunSatisFiyatiAdetDataGridViewTextBoxColumn.HeaderText = "UrunSatisFiyatiAdet";
            this.urunSatisFiyatiAdetDataGridViewTextBoxColumn.Name = "urunSatisFiyatiAdetDataGridViewTextBoxColumn";
            // 
            // urunEkilmeTarihiDataGridViewTextBoxColumn
            // 
            this.urunEkilmeTarihiDataGridViewTextBoxColumn.DataPropertyName = "UrunEkilmeTarihi";
            this.urunEkilmeTarihiDataGridViewTextBoxColumn.HeaderText = "UrunEkilmeTarihi";
            this.urunEkilmeTarihiDataGridViewTextBoxColumn.Name = "urunEkilmeTarihiDataGridViewTextBoxColumn";
            // 
            // tahminiHasatZamaniDataGridViewTextBoxColumn
            // 
            this.tahminiHasatZamaniDataGridViewTextBoxColumn.DataPropertyName = "TahminiHasatZamani";
            this.tahminiHasatZamaniDataGridViewTextBoxColumn.HeaderText = "TahminiHasatZamani";
            this.tahminiHasatZamaniDataGridViewTextBoxColumn.Name = "tahminiHasatZamaniDataGridViewTextBoxColumn";
            // 
            // tblDepoUygulamasıBindingSource
            // 
            this.tblDepoUygulamasıBindingSource.DataMember = "Tbl_DepoUygulaması";
            this.tblDepoUygulamasıBindingSource.DataSource = this.depoUygulamasiVeriTabaniDataSet4;
            // 
            // depoUygulamasiVeriTabaniDataSet4
            // 
            this.depoUygulamasiVeriTabaniDataSet4.DataSetName = "DepoUygulamasiVeriTabaniDataSet4";
            this.depoUygulamasiVeriTabaniDataSet4.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tbl_DepoUygulamasıTableAdapter
            // 
            this.tbl_DepoUygulamasıTableAdapter.ClearBeforeFill = true;
            // 
            // Depo_Yönetimi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(919, 591);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "Depo_Yönetimi";
            this.Text = "Ürün İşlemler";
            this.Load += new System.EventHandler(this.Depo_Yönetimi_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblDepoUygulamasıBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.depoUygulamasiVeriTabaniDataSet4)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox Txtid;
        private System.Windows.Forms.TextBox TxtAd;
        private System.Windows.Forms.Button BtnEkle;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripTextBox toolStripTextBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox TxtToplamUrunAdeti;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox TxtEkilmisUrunAdeti;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ToolStripMenuItem ürünİşlemlerToolStripMenuItem;
        private System.Windows.Forms.Button BtnGuncelleme;
        private System.Windows.Forms.Button BtnListeleme;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button BtnSilme;
        private System.Windows.Forms.MaskedTextBox MskUrunHasat;
        private System.Windows.Forms.MaskedTextBox MskUrunEkilme;
        private System.Windows.Forms.MaskedTextBox MskUrunSatisFiyati;
        private System.Windows.Forms.MaskedTextBox MskUrunAlisFiyati;
        private System.Windows.Forms.ToolStripMenuItem finansalİşlemlerToolStripMenuItem;
        private System.Windows.Forms.Button BtnTemizle;
        private DepoUygulamasiVeriTabaniDataSet4 depoUygulamasiVeriTabaniDataSet4;
        private System.Windows.Forms.BindingSource tblDepoUygulamasıBindingSource;
        private DepoUygulamasiVeriTabaniDataSet4TableAdapters.Tbl_DepoUygulamasıTableAdapter tbl_DepoUygulamasıTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn urunidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn urunAdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn toplamUrunAdetDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ekilmisUrunAdetDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn urunAlisFiyatiAdetDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn urunSatisFiyatiAdetDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn urunEkilmeTarihiDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tahminiHasatZamaniDataGridViewTextBoxColumn;
    }
}