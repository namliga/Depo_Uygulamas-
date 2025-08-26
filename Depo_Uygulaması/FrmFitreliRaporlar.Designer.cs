namespace Depo_Uygulaması
{
    partial class FrmFitreliRaporlar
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
            this.depoUygulamasiVeriTabaniDataSet8 = new Depo_Uygulaması.DepoUygulamasiVeriTabaniDataSet8();
            this.depoUygulamasiVeriTabaniDataSet8BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.Tbl_DepoUygulamasıBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.depoUygulamasiVeriTabaniDataSet8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.depoUygulamasiVeriTabaniDataSet8BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Tbl_DepoUygulamasıBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSetFitre";
            reportDataSource1.Value = this.depoUygulamasiVeriTabaniDataSet8BindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Depo_Uygulaması.ReportFitreli.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(752, 378);
            this.reportViewer1.TabIndex = 0;
            // 
            // depoUygulamasiVeriTabaniDataSet8
            // 
            this.depoUygulamasiVeriTabaniDataSet8.DataSetName = "DepoUygulamasiVeriTabaniDataSet8";
            this.depoUygulamasiVeriTabaniDataSet8.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // depoUygulamasiVeriTabaniDataSet8BindingSource
            // 
            this.depoUygulamasiVeriTabaniDataSet8BindingSource.DataSource = this.depoUygulamasiVeriTabaniDataSet8;
            this.depoUygulamasiVeriTabaniDataSet8BindingSource.Position = 0;
            // 
            // Tbl_DepoUygulamasıBindingSource
            // 
            this.Tbl_DepoUygulamasıBindingSource.DataMember = "Tbl_DepoUygulaması";
            this.Tbl_DepoUygulamasıBindingSource.DataSource = this.depoUygulamasiVeriTabaniDataSet8;
            // 
            // FrmFitreliRaporlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(752, 378);
            this.Controls.Add(this.reportViewer1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FrmFitreliRaporlar";
            this.Text = "FrmFitreliRaporlar";
            this.Load += new System.EventHandler(this.FrmFitreliRaporlar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.depoUygulamasiVeriTabaniDataSet8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.depoUygulamasiVeriTabaniDataSet8BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Tbl_DepoUygulamasıBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource depoUygulamasiVeriTabaniDataSet8BindingSource;
        private DepoUygulamasiVeriTabaniDataSet8 depoUygulamasiVeriTabaniDataSet8;
        private System.Windows.Forms.BindingSource Tbl_DepoUygulamasıBindingSource;
    }
}