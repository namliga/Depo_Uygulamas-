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
    public partial class Frm_istatislikler: Form
    {
        public Frm_istatislikler()
        {
            InitializeComponent();
        }

        int UrunMasraf = 0;
        int GenelMasraf = 0;
        int UrunKazanc = 0;

        BaglantiSinif bgl = new BaglantiSinif();

        private void Frm_istatislikler_Load(object sender, EventArgs e)
        {
            SqlConnection Baglanti1 = new SqlConnection(bgl.Adres);

            // Mevcut ürünlerin Toplam ürün adeti 0' dan büyük olanları çıkartıyor.
            Baglanti1.Open();

            SqlCommand KomutMevcutUrun = new SqlCommand("Select Count (UrunAd) From Tbl_DepoUygulaması Where ToplamUrunAdet > 0", Baglanti1);
            SqlDataReader KMU = KomutMevcutUrun.ExecuteReader();

            while (KMU.Read())
            {
                LblMevcutUrun.Text = KMU[0].ToString();
            }

            Baglanti1.Close();

            // Envanterde ki Toplam ürün sayısının toplamını çıkartıyor.

            Baglanti1.Open();

            SqlCommand KomutToplamUrunSayisi = new SqlCommand("Select SUM (ToplamUrunAdet) From Tbl_DepoUygulaması", Baglanti1);
            SqlDataReader KTUS = KomutToplamUrunSayisi.ExecuteReader();
            while (KTUS.Read())
            {
                LblToplamUrun.Text = KTUS[0].ToString();
            }

            Baglanti1.Close();

            // Ekilmiş Ürünlerin sayısının toplamını çıkartıyor.

            Baglanti1.Open();

            SqlCommand KomutToplamEkiliUrunSayisi = new SqlCommand("Select SUM (EkilmisUrunAdet) From Tbl_DepoUygulaması", Baglanti1);
            SqlDataReader KTEUS = KomutToplamUrunSayisi.ExecuteReader();
            while (KTEUS.Read())
            {
                LblEkiliUrun.Text = KTEUS[0].ToString();
            }

            Baglanti1.Close();


            Baglanti1.Open();

            SqlCommand KomutToplamUrunMasraf = new SqlCommand("Select SUM (MasraflarGiren) From Tbl_DepoUygulaması", Baglanti1);
            SqlDataReader KTUM = KomutToplamUrunMasraf.ExecuteReader();
            while (KTUM.Read())
            {
                LblToplamUrunMasraf.Text = KTUM[0].ToString();
                UrunMasraf = Convert.ToInt32(KTUM[0]);
            }

            Baglanti1.Close();


            Baglanti1.Open();

            SqlCommand KomutGenelMasraf = new SqlCommand("Select SUM (GenelMasraf) From Tbl_DepoUygulaması", Baglanti1);
            SqlDataReader KGM = KomutGenelMasraf.ExecuteReader();
            while (KGM.Read())
            {
                LblGenelMasraf.Text = KGM[0].ToString();
                GenelMasraf = Convert.ToInt32(KGM[0]);
            }

            Baglanti1.Close();

            Baglanti1.Open();

            SqlCommand KomutKazancGiren = new SqlCommand("Select SUM (KazancGiren) From Tbl_DepoUygulaması", Baglanti1);
            SqlDataReader KKG = KomutKazancGiren.ExecuteReader();
            while (KKG.Read())
            {
                LblToplamSatis.Text = KKG[0].ToString();
                UrunKazanc = Convert.ToInt32(KKG[0]);
            }
            Baglanti1.Close();

            int ToplamKar = UrunKazanc - (GenelMasraf + UrunMasraf);
            LblToplamKar.Text = ToplamKar.ToString();
        }
    }
}
