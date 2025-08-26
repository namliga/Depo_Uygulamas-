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
    public partial class Finansal_islemler: Form
    {
        public Finansal_islemler()
        {
            InitializeComponent();
        }


        BaglantiSinif bgl = new BaglantiSinif();


        private void toolStripTextBox1_Click(object sender, EventArgs e)
        {
            Ürün_Ara Ua = new Ürün_Ara();
            Ua.Show();
            this.Close();
        }

        private void ürünİşlemlerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Depo_Yönetimi Dy = new Depo_Yönetimi();
            Dy.Show();
            this.Close();
        }

        private void Finansal_islemler_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'depoUygulamasiVeriTabaniDataSet8.Tbl_DepoUygulaması' table. You can move, or remove it, as needed.
            this.tbl_DepoUygulamasıTableAdapter1.Fill(this.depoUygulamasiVeriTabaniDataSet8.Tbl_DepoUygulaması);

            dataGridView1.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;

            dataGridView1.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            // TODO: This line of code loads data into the 'depoUygulamasiVeriTabaniDataSet5.Tbl_DepoUygulaması' table. You can move, or remove it, as needed.
            this.tbl_DepoUygulamasıTableAdapter.Fill(this.depoUygulamasiVeriTabaniDataSet5.Tbl_DepoUygulaması);

        }

        private void BtnGrafikler_Click(object sender, EventArgs e)
        {
            Frm_Grafikler frmG = new Frm_Grafikler();
            frmG.Show();
        }

        private void BtnMasrafEkle_Click(object sender, EventArgs e)
        {
            SqlConnection Baglanti1 = new SqlConnection(bgl.Adres);

            Baglanti1.Open();

            SqlCommand KomutMasrafEkle = new SqlCommand("UPDATE Tbl_DepoUygulaması SET MasraflarGiren = MasraflarGiren + @EklenecekTutar, KayitTarihi = GETDATE()  Where UrunAd = @p1", Baglanti1);
            SqlCommand KomutUrunEkle = new SqlCommand("UPDATE Tbl_DepoUygulaması SET ToplamUrunAdet = ToplamUrunAdet + @EklenecekUrun Where, KayitTarihi = GETDATE()  UrunAd = @p1", Baglanti1);
            SqlCommand KomutGenelMasraf = new SqlCommand("UPDATE Tbl_DepoUygulaması SET GenelMasraf = GenelMasraf + @EklenecekGenelMasraf, KayitTarihi = GETDATE()  Where UrunAd = @p1", Baglanti1);

            KomutMasrafEkle.Parameters.AddWithValue("@p1", CmbUrunid.Text);
            KomutMasrafEkle.Parameters.AddWithValue("@EklenecekTutar", MskMasrafTutar.Text);
            KomutMasrafEkle.ExecuteNonQuery();

            KomutUrunEkle.Parameters.AddWithValue("@p1", CmbUrunid.Text);
            KomutUrunEkle.Parameters.AddWithValue("@EklenecekUrun", MskAlinanurun.Text);
            KomutUrunEkle.ExecuteNonQuery();

            KomutGenelMasraf.Parameters.AddWithValue("@p1", CmbUrunid.Text);
            KomutGenelMasraf.Parameters.AddWithValue("@EklenecekGenelMasraf", MskGenelMasraf.Text);
            KomutGenelMasraf.ExecuteNonQuery();

            MessageBox.Show("Masraf Eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Baglanti1.Close();
            // TODO: This line of code loads data into the 'depoUygulamasiVeriTabaniDataSet8.Tbl_DepoUygulaması' table. You can move, or remove it, as needed.
            this.tbl_DepoUygulamasıTableAdapter1.Fill(this.depoUygulamasiVeriTabaniDataSet8.Tbl_DepoUygulaması);

            dataGridView1.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;

            dataGridView1.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
        }

        private void BtnSatisEkle_Click(object sender, EventArgs e)
        {
            SqlConnection Baglanti1 = new SqlConnection(bgl.Adres);

            Baglanti1.Open();

            SqlCommand KomutSatisEkle = new SqlCommand("UPDATE Tbl_DepoUygulaması SET KazancGiren = KazancGiren + @EklenecekKazanc, KayitTarihi = GETDATE()  where UrunAd = @p1", Baglanti1);
            SqlCommand KomutUrunCikart = new SqlCommand("UPDATE Tbl_DepoUygulaması SET ToplamUrunAdet = ToplamUrunAdet - @CikartilacakUrun, KayitTarihi = GETDATE()  Where UrunAd = @p1", Baglanti1);
            SqlCommand KomutEkilmisUrunCikart = new SqlCommand("UPDATE Tbl_DepoUygulaması SET EkilmisUrunAdet = EkilmisUrunAdet - @CikartilacakUrun, KayitTarihi = GETDATE()  Where UrunAd = @p1", Baglanti1);

            KomutSatisEkle.Parameters.AddWithValue("@p1",CmbSatisUrunid.Text);
            KomutSatisEkle.Parameters.AddWithValue("@EklenecekKazanc", MskSatistutar.Text);
            KomutSatisEkle.ExecuteNonQuery();

            KomutUrunCikart.Parameters.AddWithValue("@p1", CmbSatisUrunid.Text);
            KomutUrunCikart.Parameters.AddWithValue("@CikartilacakUrun", MskSatilanurun.Text);
            KomutUrunCikart.ExecuteNonQuery();

            KomutEkilmisUrunCikart.Parameters.AddWithValue("@p1", CmbSatisUrunid.Text);
            KomutEkilmisUrunCikart.Parameters.AddWithValue("@CikartilacakUrun", MskSatilanurun.Text);
            KomutEkilmisUrunCikart.ExecuteNonQuery();

            MessageBox.Show("Satış Eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Baglanti1.Close();
            // TODO: This line of code loads data into the 'depoUygulamasiVeriTabaniDataSet8.Tbl_DepoUygulaması' table. You can move, or remove it, as needed.
            this.tbl_DepoUygulamasıTableAdapter1.Fill(this.depoUygulamasiVeriTabaniDataSet8.Tbl_DepoUygulaması);

            dataGridView1.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;

            dataGridView1.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
        }

        private void Btnistatislik_Click(object sender, EventArgs e)
        {
            Frm_istatislikler istatistik = new Frm_istatislikler();
            istatistik.Show();
        }

        private void BtnRaporlar_Click(object sender, EventArgs e)
        {
            FrmRaporlar frmRapor = new FrmRaporlar();
            frmRapor.Show();
        }

        private void BtnGetir_Click(object sender, EventArgs e)
        {
            DateTime BaslangicTarihi = DtpilkDate.Value.Date;
            DateTime BitisTarihi = DtpSonDate.Value.Date.AddDays(1).AddTicks(-1);

            SqlConnection Baglanti1 = new SqlConnection(bgl.Adres);

            Baglanti1.Open();

            SqlCommand KomutGetir = new SqlCommand("SELECT * From Tbl_DepoUygulaması WHERE KayitTarihi BETWEEN @Baslangic AND @Bitis", Baglanti1);
            KomutGetir.Parameters.AddWithValue("@Baslangic", BaslangicTarihi);
            KomutGetir.Parameters.AddWithValue("@Bitis", BitisTarihi);
            KomutGetir.ExecuteNonQuery();

            SqlDataAdapter DAGetir = new SqlDataAdapter(KomutGetir);
            DataTable DTGetir = new DataTable();
            DAGetir.Fill(DTGetir);

            dataGridView1.DataSource = DTGetir;

            Baglanti1.Close();


            Baglanti1.Open();

            SqlCommand KomutBilgiGetir = new SqlCommand("SELECT  SUM(GenelMasraf), SUM(MasraflarGiren), SUM(KazancGiren), SUM(GenelMasraf + MasraflarGiren), SUM(KazancGiren - (GenelMasraf + MasraflarGiren)) FROM Tbl_DepoUygulaması WHERE KayitTarihi BETWEEN @Baslangic AND @Bitis", Baglanti1);
            KomutBilgiGetir.Parameters.AddWithValue("@Baslangic", BaslangicTarihi);
            KomutBilgiGetir.Parameters.AddWithValue("@Bitis", BitisTarihi);
            KomutBilgiGetir.ExecuteNonQuery();

            SqlDataReader DRKBG = KomutBilgiGetir.ExecuteReader();

            if (DRKBG.Read())
            {
                LblGenelMasraf.Text = DRKBG[0] != DBNull.Value ? DRKBG[0].ToString() : "0";
                LblGirenMasraf.Text = DRKBG[1] != DBNull.Value ? DRKBG[1].ToString() : "0";
                LblSatisKari.Text = DRKBG[2] != DBNull.Value ? DRKBG[2].ToString() : "0";
                LblToplamMasraf.Text = DRKBG[3] != DBNull.Value ? DRKBG[3].ToString() : "0";   
                LblToplamKar.Text = DRKBG[4] != DBNull.Value ? DRKBG[4].ToString() : "0";
            }

            Baglanti1.Close();
        }

        private void BtnFitreliRapor_Click(object sender, EventArgs e)
        {
            FrmFitreliRaporlar FFR = new FrmFitreliRaporlar();
            FFR.BaslangicTarihi = DtpilkDate.Value.Date;
            FFR.BitisTarihi = DtpSonDate.Value.Date.AddDays(1).AddTicks(-1);
            FFR.Show();
        }
    }
}
