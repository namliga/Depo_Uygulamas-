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
    public partial class Frm_Giris: Form
    {
        public Frm_Giris()
        {
            InitializeComponent();
        }

        BaglantiSinif bgl = new BaglantiSinif();

        private void button1_Click(object sender, EventArgs e)
        {

            SqlConnection Baglanti1 = new SqlConnection(bgl.Adres);

            Baglanti1.Open();

            SqlCommand KomutGiris = new SqlCommand("Select * From Tbl_Giris where Kullaniciadi = @p1 and Sifre = @p2", Baglanti1);
            KomutGiris.Parameters.AddWithValue("@p1", TxtKullaniciadi.Text);
            KomutGiris.Parameters.AddWithValue("@p2", TxtSifre.Text);
            SqlDataReader dr = KomutGiris.ExecuteReader();
            if (dr.Read())
            {
                Depo_Yönetimi DY = new Depo_Yönetimi();
                DY.Show();
                this.Hide();
            }

            else
            {
                MessageBox.Show("Hatalı Kullanıcı adı veya şifre girdiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TxtSifre.Clear();
            }
            
            Baglanti1.Close();
        }
    }
}
