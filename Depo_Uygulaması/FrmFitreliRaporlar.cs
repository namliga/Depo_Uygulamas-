
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace Depo_Uygulaması
{
    public partial class FrmFitreliRaporlar: Form 
    {
        public FrmFitreliRaporlar()
        {
            InitializeComponent();
        }

        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }

       
        BaglantiSinif bgl = new BaglantiSinif();

        private void FrmFitreliRaporlar_Load(object sender, EventArgs e)
        {
            SqlConnection Baglanti1 = new SqlConnection(bgl.Adres);

            Baglanti1.Open();

            SqlCommand KomutGetir = new SqlCommand("SELECT * From Tbl_DepoUygulaması WHERE KayitTarihi BETWEEN @Baslangic AND @Bitis", Baglanti1);
            KomutGetir.Parameters.AddWithValue("@Baslangic", BaslangicTarihi);
            KomutGetir.Parameters.AddWithValue("@Bitis", BitisTarihi);
            KomutGetir.ExecuteNonQuery();

            SqlDataAdapter DAGetir = new SqlDataAdapter(KomutGetir);
            DataTable DTGetir = new DataTable();
            DAGetir.Fill(DTGetir);

            ReportDataSource RDS = new ReportDataSource("DataSetFitre", DTGetir);
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(RDS);

            reportViewer1.LocalReport.ReportEmbeddedResource = "Depo_Uygulaması.ReportFitreli.rdlc";


            this.reportViewer1.RefreshReport();

            Baglanti1.Close();

        }
    }
}
