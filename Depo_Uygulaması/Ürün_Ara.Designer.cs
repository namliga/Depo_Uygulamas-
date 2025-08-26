namespace Depo_Uygulaması
{
    partial class Ürün_Ara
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
            this.Btn_Ara = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.ürünİşlemlerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripTextBox1 = new System.Windows.Forms.ToolStripTextBox();
            this.finansalİşlemlerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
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
            this.depoUygulamasiVeriTabaniDataSet = new Depo_Uygulaması.DepoUygulamasiVeriTabaniDataSet();
            this.tbl_DepoUygulamasıTableAdapter = new Depo_Uygulaması.DepoUygulamasiVeriTabaniDataSetTableAdapters.Tbl_DepoUygulamasıTableAdapter();
            this.BtnListeleYakinTarih = new System.Windows.Forms.Button();
            this.TxtUrunadArama = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.BtnListeleUzakTarih = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblDepoUygulamasıBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.depoUygulamasiVeriTabaniDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // Btn_Ara
            // 
            this.Btn_Ara.Location = new System.Drawing.Point(386, 50);
            this.Btn_Ara.Name = "Btn_Ara";
            this.Btn_Ara.Size = new System.Drawing.Size(111, 31);
            this.Btn_Ara.TabIndex = 2;
            this.Btn_Ara.Text = "Ara";
            this.Btn_Ara.UseVisualStyleBackColor = true;
            this.Btn_Ara.Click += new System.EventHandler(this.Btn_Ara_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ürünİşlemlerToolStripMenuItem,
            this.toolStripTextBox1,
            this.finansalİşlemlerToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1070, 27);
            this.menuStrip1.TabIndex = 7;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // ürünİşlemlerToolStripMenuItem
            // 
            this.ürünİşlemlerToolStripMenuItem.Name = "ürünİşlemlerToolStripMenuItem";
            this.ürünİşlemlerToolStripMenuItem.Size = new System.Drawing.Size(89, 23);
            this.ürünİşlemlerToolStripMenuItem.Text = "Ürün İşlemler";
            this.ürünİşlemlerToolStripMenuItem.Click += new System.EventHandler(this.ürünİşlemlerToolStripMenuItem_Click);
            // 
            // toolStripTextBox1
            // 
            this.toolStripTextBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.toolStripTextBox1.Name = "toolStripTextBox1";
            this.toolStripTextBox1.Size = new System.Drawing.Size(100, 23);
            this.toolStripTextBox1.Text = "Ürün Ara";
            // 
            // finansalİşlemlerToolStripMenuItem
            // 
            this.finansalİşlemlerToolStripMenuItem.Name = "finansalİşlemlerToolStripMenuItem";
            this.finansalİşlemlerToolStripMenuItem.Size = new System.Drawing.Size(106, 23);
            this.finansalİşlemlerToolStripMenuItem.Text = "Finansal İşlemler";
            this.finansalİşlemlerToolStripMenuItem.Click += new System.EventHandler(this.finansalİşlemlerToolStripMenuItem_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dataGridView1);
            this.groupBox1.Location = new System.Drawing.Point(12, 93);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1046, 441);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Ürünler";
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
            this.dataGridView1.Location = new System.Drawing.Point(3, 27);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1040, 411);
            this.dataGridView1.TabIndex = 0;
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
            this.tblDepoUygulamasıBindingSource.DataSource = this.depoUygulamasiVeriTabaniDataSet;
            // 
            // depoUygulamasiVeriTabaniDataSet
            // 
            this.depoUygulamasiVeriTabaniDataSet.DataSetName = "DepoUygulamasiVeriTabaniDataSet";
            this.depoUygulamasiVeriTabaniDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tbl_DepoUygulamasıTableAdapter
            // 
            this.tbl_DepoUygulamasıTableAdapter.ClearBeforeFill = true;
            // 
            // BtnListeleYakinTarih
            // 
            this.BtnListeleYakinTarih.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnListeleYakinTarih.Location = new System.Drawing.Point(562, 50);
            this.BtnListeleYakinTarih.Name = "BtnListeleYakinTarih";
            this.BtnListeleYakinTarih.Size = new System.Drawing.Size(196, 31);
            this.BtnListeleYakinTarih.TabIndex = 9;
            this.BtnListeleYakinTarih.Text = "Tarihe göre listele(Yakın)";
            this.BtnListeleYakinTarih.UseVisualStyleBackColor = true;
            this.BtnListeleYakinTarih.Click += new System.EventHandler(this.BtnListeleYakinTarih_Click);
            // 
            // TxtUrunadArama
            // 
            this.TxtUrunadArama.Location = new System.Drawing.Point(171, 50);
            this.TxtUrunadArama.Name = "TxtUrunadArama";
            this.TxtUrunadArama.Size = new System.Drawing.Size(154, 31);
            this.TxtUrunadArama.TabIndex = 11;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(61, 53);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 25);
            this.label2.TabIndex = 10;
            this.label2.Text = "Ürün Adı:";
            // 
            // BtnListeleUzakTarih
            // 
            this.BtnListeleUzakTarih.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnListeleUzakTarih.Location = new System.Drawing.Point(764, 50);
            this.BtnListeleUzakTarih.Name = "BtnListeleUzakTarih";
            this.BtnListeleUzakTarih.Size = new System.Drawing.Size(196, 31);
            this.BtnListeleUzakTarih.TabIndex = 12;
            this.BtnListeleUzakTarih.Text = "Tarihe göre listele(Uzak)";
            this.BtnListeleUzakTarih.UseVisualStyleBackColor = true;
            this.BtnListeleUzakTarih.Click += new System.EventHandler(this.BtnListeleUzakTarih_Click);
            // 
            // Ürün_Ara
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1070, 546);
            this.Controls.Add(this.BtnListeleUzakTarih);
            this.Controls.Add(this.TxtUrunadArama);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.BtnListeleYakinTarih);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.Btn_Ara);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "Ürün_Ara";
            this.Text = "Ürün_Ara";
            this.Load += new System.EventHandler(this.Ürün_Ara_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblDepoUygulamasıBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.depoUygulamasiVeriTabaniDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button Btn_Ara;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ürünİşlemlerToolStripMenuItem;
        private System.Windows.Forms.ToolStripTextBox toolStripTextBox1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private DepoUygulamasiVeriTabaniDataSet depoUygulamasiVeriTabaniDataSet;
        private System.Windows.Forms.BindingSource tblDepoUygulamasıBindingSource;
        private DepoUygulamasiVeriTabaniDataSetTableAdapters.Tbl_DepoUygulamasıTableAdapter tbl_DepoUygulamasıTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn urunidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn urunAdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn toplamUrunAdetDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ekilmisUrunAdetDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn urunAlisFiyatiAdetDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn urunSatisFiyatiAdetDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn urunEkilmeTarihiDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tahminiHasatZamaniDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button BtnListeleYakinTarih;
        private System.Windows.Forms.ToolStripMenuItem finansalİşlemlerToolStripMenuItem;
        private System.Windows.Forms.TextBox TxtUrunadArama;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button BtnListeleUzakTarih;
    }
}