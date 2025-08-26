using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Depo_Uygulaması
{
    public partial class FrmRaporlar: Form
    {
        public FrmRaporlar()
        {
            InitializeComponent();
        }



        private void FrmRaporlar_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'depoUygulamasiVeriTabaniDataSet7.Tbl_DepoUygulaması' table. You can move, or remove it, as needed.
            this.tbl_DepoUygulamasıTableAdapter.Fill(this.depoUygulamasiVeriTabaniDataSet7.Tbl_DepoUygulaması);

            this.reportViewer1.RefreshReport();
        }
    }
}
