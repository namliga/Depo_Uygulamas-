namespace Depo_Uygulaması
{
    partial class FrmRaporlar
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.depoUygulamasiVeriTabaniDataSet7 = new Depo_Uygulaması.DepoUygulamasiVeriTabaniDataSet7();
            this.tblDepoUygulamasıBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tbl_DepoUygulamasıTableAdapter = new Depo_Uygulaması.DepoUygulamasiVeriTabaniDataSet7TableAdapters.Tbl_DepoUygulamasıTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.depoUygulamasiVeriTabaniDataSet7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblDepoUygulamasıBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.tblDepoUygulamasıBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Depo_Uygulaması.Report1.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(800, 450);
            this.reportViewer1.TabIndex = 0;
            // 
            // depoUygulamasiVeriTabaniDataSet7
            // 
            this.depoUygulamasiVeriTabaniDataSet7.DataSetName = "DepoUygulamasiVeriTabaniDataSet7";
            this.depoUygulamasiVeriTabaniDataSet7.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblDepoUygulamasıBindingSource
            // 
            this.tblDepoUygulamasıBindingSource.DataMember = "Tbl_DepoUygulaması";
            this.tblDepoUygulamasıBindingSource.DataSource = this.depoUygulamasiVeriTabaniDataSet7;
            // 
            // tbl_DepoUygulamasıTableAdapter
            // 
            this.tbl_DepoUygulamasıTableAdapter.ClearBeforeFill = true;
            // 
            // FrmRaporlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.reportViewer1);
            this.Name = "FrmRaporlar";
            this.Text = "FrmRaporlar";
            this.Load += new System.EventHandler(this.FrmRaporlar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.depoUygulamasiVeriTabaniDataSet7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblDepoUygulamasıBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private DepoUygulamasiVeriTabaniDataSet7 depoUygulamasiVeriTabaniDataSet7;
        private System.Windows.Forms.BindingSource tblDepoUygulamasıBindingSource;
        private DepoUygulamasiVeriTabaniDataSet7TableAdapters.Tbl_DepoUygulamasıTableAdapter tbl_DepoUygulamasıTableAdapter;
    }
}