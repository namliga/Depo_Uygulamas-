using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Depo_Uygulaması
{
    public partial class Frm_Grafikler: Form
    {
        public Frm_Grafikler()
        {
            InitializeComponent();
        }

        BaglantiSinif bgl = new BaglantiSinif();
        private void Frm_Grafikler_Load(object sender, EventArgs e)
        {
            SqlConnection Baglanti1 = new SqlConnection(bgl.Adres);

            Baglanti1.Open();

            SqlCommand KomutGrafik = new SqlCommand("Select UrunAd , SUM(ToplamUrunAdet) From Tbl_DepoUygulaması Group by Urunad", Baglanti1);
            SqlDataReader DrGrafik = KomutGrafik.ExecuteReader();
            while (DrGrafik.Read())
            {
                int ToplamAdet = Convert.ToInt32(DrGrafik[1]);

                if (ToplamAdet > 0)
                {
                    chart1.Series["Toplam Ürünler"].Points.AddXY(DrGrafik[0], DrGrafik[1]);
                }
            }
            Baglanti1.Close();

            Baglanti1.Open();

            SqlCommand KomutGrafik2 = new SqlCommand("Select UrunAd , SUM(EkilmisUrunAdet) From Tbl_DepoUygulaması Group by Urunad", Baglanti1);
            SqlDataReader DrGrafik2 = KomutGrafik2.ExecuteReader();
            while (DrGrafik2.Read())
            {
                int Ekilmisadet = Convert.ToInt32(DrGrafik2[1]);

                if (Ekilmisadet > 0)
                {
                    chart2.Series["Ekili Ürünler"].Points.AddXY(DrGrafik2[0], DrGrafik2[1]);
                }
            }

            Baglanti1.Close();
        }
    }
}
