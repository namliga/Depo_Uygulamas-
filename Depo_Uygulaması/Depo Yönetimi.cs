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
    public partial class Depo_Yönetimi: Form
    {
        public Depo_Yönetimi()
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

        private void Depo_Yönetimi_Load(object sender, EventArgs e)
        {
            SqlConnection Baglanti1 = new SqlConnection(bgl.Adres);


            // TODO: This line of code loads data into the 'depoUygulamasiVeriTabaniDataSet4.Tbl_DepoUygulaması' table. You can move, or remove it, as needed.
            this.tbl_DepoUygulamasıTableAdapter.Fill(this.depoUygulamasiVeriTabaniDataSet4.Tbl_DepoUygulaması);
            SqlDataAdapter da = new SqlDataAdapter("SELECT Urunid, UrunAd, ToplamUrunAdet, EkilmisUrunAdet, UrunAlisFiyatiadet, UrunSatisFiyatiAdet, " +
                                           "FORMAT(UrunEkilmeTarihi, 'dd.MM.yyyy') AS UrunEkilmeTarihi, " +
                                           "FORMAT(TahminiHasatZamani, 'dd.MM.yyyy') AS TahminiHasatZamani " +
                                           "FROM Tbl_Depouygulaması ORDER BY Urunid ASC", Baglanti1);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            this.tbl_DepoUygulamasıTableAdapter.Fill(this.depoUygulamasiVeriTabaniDataSet4.Tbl_DepoUygulaması);
            dataGridView1.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            dataGridView1.Columns[7].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            Txtid.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            TxtAd.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            TxtToplamUrunAdeti.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            TxtEkilmisUrunAdeti.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            MskUrunAlisFiyati.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            MskUrunSatisFiyati.Text = dataGridView1.Rows[secilen].Cells[5].Value.ToString();
            if (DateTime.TryParse(dataGridView1.Rows[secilen].Cells[6].Value.ToString(), out DateTime ekilmeTarihi))
            {
                MskUrunEkilme.Text = ekilmeTarihi.ToString("dd.MM.yyyy");
            }
            else
            {
                MskUrunEkilme.Text = "";
            }

            if (DateTime.TryParse(dataGridView1.Rows[secilen].Cells[7].Value.ToString(), out DateTime hasatTarihi))
            {
                MskUrunHasat.Text = hasatTarihi.ToString("dd.MM.yyyy");
            }
            else
            {
                MskUrunHasat.Text = "";
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            SqlConnection Baglanti1 = new SqlConnection(bgl.Adres);

            Baglanti1.Open();

            SqlCommand Ekle = new SqlCommand("insert into Tbl_Depouygulaması (UrunAd, ToplamUrunAdet, EkilmisUrunAdet, UrunAlisFiyatiadet, UrunSatisFiyatiAdet, UrunEkilmeTarihi, TahminiHasatZamani) values ( @U1 , @U2 , @U3 , @U4 , @U5 , @U6 , @U7)", Baglanti1);
            
            Ekle.Parameters.AddWithValue("@U1", TxtAd.Text);
            Ekle.Parameters.AddWithValue("@U2", TxtToplamUrunAdeti.Text);
            Ekle.Parameters.AddWithValue("@U3", TxtEkilmisUrunAdeti.Text);
            Ekle.Parameters.AddWithValue("@U4", MskUrunAlisFiyati.Text);
            Ekle.Parameters.AddWithValue("@U5", MskUrunSatisFiyati.Text);
            Ekle.Parameters.AddWithValue("@U6", DateTime.ParseExact(MskUrunEkilme.Text, "dd.MM.yyyy", null).ToString("yyyy-MM-dd"));
            Ekle.Parameters.AddWithValue("@U7", DateTime.ParseExact(MskUrunHasat.Text, "dd.MM.yyyy", null).ToString("yyyy-MM-dd"));

            Ekle.ExecuteNonQuery();

            Baglanti1.Close();

            MessageBox.Show("Bilgiler eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnListeleme_Click(object sender, EventArgs e)
        {
            SqlConnection Baglanti1 = new SqlConnection(bgl.Adres);

            SqlDataAdapter da = new SqlDataAdapter("SELECT Urunid, UrunAd, ToplamUrunAdet, EkilmisUrunAdet, UrunAlisFiyatiadet, UrunSatisFiyatiAdet, " +
                                           "FORMAT(UrunEkilmeTarihi, 'dd.MM.yyyy') AS UrunEkilmeTarihi, " +
                                           "FORMAT(TahminiHasatZamani, 'dd.MM.yyyy') AS TahminiHasatZamani " +
                                           "FROM Tbl_Depouygulaması ORDER BY Urunid ASC", Baglanti1);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            this.tbl_DepoUygulamasıTableAdapter.Fill(this.depoUygulamasiVeriTabaniDataSet4.Tbl_DepoUygulaması);
            dataGridView1.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            dataGridView1.Columns[7].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
        }

        private void BtnGuncelleme_Click(object sender, EventArgs e)
        {
            SqlConnection Baglanti1 = new SqlConnection(bgl.Adres);

            Baglanti1.Open();

            SqlCommand KomutGuncelle = new SqlCommand("Update Tbl_Depouygulaması set UrunAd = @UrunAd, ToplamUrunAdet = @ToplamUrunAdet, EkilmisUrunAdet = @EkilmisUrunAdet , UrunAlisFiyatiadet = @UrunAlisFiyatiadet , UrunSatisFiyatiAdet = @UrunSatisFiyatiAdet , UrunEkilmeTarihi = @UrunEkilmeTarihi , TahminiHasatZamani = @TahminiHasatZamani Where Urunid = @Urunid ", Baglanti1);
            KomutGuncelle.Parameters.AddWithValue("@UrunAd", TxtAd.Text);
            KomutGuncelle.Parameters.AddWithValue("@ToplamUrunAdet", TxtToplamUrunAdeti.Text);
            KomutGuncelle.Parameters.AddWithValue("@EkilmisUrunAdet", TxtEkilmisUrunAdeti.Text);
            KomutGuncelle.Parameters.AddWithValue("@UrunAlisFiyatiadet", MskUrunAlisFiyati.Text);
            KomutGuncelle.Parameters.AddWithValue("@UrunSatisFiyatiAdet", MskUrunSatisFiyati.Text);
            KomutGuncelle.Parameters.AddWithValue("@UrunEkilmeTarihi", DateTime.Parse(MskUrunEkilme.Text).ToString("yyyy-MM-dd"));
            KomutGuncelle.Parameters.AddWithValue("@TahminiHasatZamani", DateTime.Parse(MskUrunHasat.Text).ToString("yyyy-MM-dd"));
            KomutGuncelle.Parameters.AddWithValue("@Urunid", Txtid.Text);

            MessageBox.Show("Bilgiler Güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            KomutGuncelle.ExecuteNonQuery();

            Baglanti1.Close();
        }

        private void BtnSilme_Click(object sender, EventArgs e)
        {
            SqlConnection Baglanti1 = new SqlConnection(bgl.Adres);

            Baglanti1.Open();
            SqlCommand KomutSil = new SqlCommand("Delete From Tbl_Depouygulaması Where Urunid = @s1", Baglanti1);
            KomutSil.Parameters.AddWithValue("@s1", Txtid.Text);
            KomutSil.ExecuteNonQuery();

            Baglanti1.Close();

            MessageBox.Show("Bilgiler Silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void finansalİşlemlerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Finansal_islemler Fi = new Finansal_islemler();
            Fi.Show();
            this.Close();
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            Txtid.Clear();
            TxtAd.Clear();
            TxtEkilmisUrunAdeti.Clear();
            TxtToplamUrunAdeti.Clear();
            MskUrunAlisFiyati.Clear();
            MskUrunEkilme.Clear();
            MskUrunHasat.Clear();
            MskUrunSatisFiyati.Clear();
            TxtAd.Focus();
        }
    }
}
