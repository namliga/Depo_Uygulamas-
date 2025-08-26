using System;
using System.Collections;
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
    public partial class Ürün_Ara: Form
    {
        public Ürün_Ara()
        {
            InitializeComponent();
        }

        BaglantiSinif bgl = new BaglantiSinif();

        private void ürünİşlemlerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Depo_Yönetimi Urunislemler = new Depo_Yönetimi();
            Urunislemler.Show();
            this.Close();
        }

        private void Ürün_Ara_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'depoUygulamasiVeriTabaniDataSet.Tbl_DepoUygulaması' table. You can move, or remove it, as needed.
            this.tbl_DepoUygulamasıTableAdapter.Fill(this.depoUygulamasiVeriTabaniDataSet.Tbl_DepoUygulaması);
            dataGridView1.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            dataGridView1.Columns[7].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;

        }

        private void finansalİşlemlerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Finansal_islemler Fi = new Finansal_islemler();
            Fi.Show();
            this.Close();
        }

        private void Btn_Ara_Click(object sender, EventArgs e)
        {
            SqlConnection Baglanti1 = new SqlConnection(bgl.Adres);

            Baglanti1.Open();

            SqlCommand KomutArama = new SqlCommand("SELECT Urunid, UrunAd, ToplamUrunAdet, EkilmisUrunAdet, UrunAlisFiyatiadet, UrunSatisFiyatiAdet, " +
    "FORMAT(UrunEkilmeTarihi, 'dd.MM.yyyy') AS UrunEkilmeTarihi, " +
    "FORMAT(TahminiHasatZamani, 'dd.MM.yyyy') AS TahminiHasatZamani " +
    "FROM [Tbl_Depouygulaması] where Urunad LIKE '%' + @p2 + '%'", Baglanti1);

            KomutArama.Parameters.AddWithValue("@p2", TxtUrunadArama.Text);
            SqlDataAdapter da = new SqlDataAdapter(KomutArama);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
            }
            else
            {
                MessageBox.Show("Bu bilgilere kayıtlı ürün bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dataGridView1.DataSource = null;
            }

            Baglanti1.Close();
        }

        private void BtnListeleYakinTarih_Click(object sender, EventArgs e)
        {

            SqlConnection Baglanti1 = new SqlConnection(bgl.Adres);

            SqlDataAdapter da = new SqlDataAdapter("SELECT Urunid, UrunAd, ToplamUrunAdet, EkilmisUrunAdet, UrunAlisFiyatiadet, UrunSatisFiyatiAdet, " +
                                           "FORMAT(UrunEkilmeTarihi, 'dd.MM.yyyy') AS UrunEkilmeTarihi, " +
                                           "FORMAT(TahminiHasatZamani, 'dd.MM.yyyy') AS TahminiHasatZamani " +
                                           "FROM Tbl_Depouygulaması ORDER BY TahminiHasatZamani ASC", Baglanti1);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            this.tbl_DepoUygulamasıTableAdapter.Fill(this.depoUygulamasiVeriTabaniDataSet.Tbl_DepoUygulaması);
            dataGridView1.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            dataGridView1.Columns[7].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
        }

        private void BtnListeleUzakTarih_Click(object sender, EventArgs e)
        {
            SqlConnection Baglanti1 = new SqlConnection(bgl.Adres);

            SqlDataAdapter da = new SqlDataAdapter("SELECT Urunid, UrunAd, ToplamUrunAdet, EkilmisUrunAdet, UrunAlisFiyatiadet, UrunSatisFiyatiAdet, " +
                                           "FORMAT(UrunEkilmeTarihi, 'dd.MM.yyyy') AS UrunEkilmeTarihi, " +
                                           "FORMAT(TahminiHasatZamani, 'dd.MM.yyyy') AS TahminiHasatZamani " +
                                           "FROM Tbl_Depouygulaması ORDER BY TahminiHasatZamani DESC", Baglanti1);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            this.tbl_DepoUygulamasıTableAdapter.Fill(this.depoUygulamasiVeriTabaniDataSet.Tbl_DepoUygulaması);
            dataGridView1.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            dataGridView1.Columns[7].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
        }
    }
}
