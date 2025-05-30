using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace Hasta_Takip_Sistemi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        frmSqlBaglanti bgl=new frmSqlBaglanti();
        private void btnKayit_Click(object sender, EventArgs e)
        {
            KayıtFormu frm=new KayıtFormu();
            frm.ShowDialog();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if(txtk_Adi.Text!=""&&txtk_Sifre.Text!="")
            {
                SqlCommand giris=new SqlCommand("girisYap",bgl.baglan());
                giris.CommandType=CommandType.StoredProcedure;
                giris.Parameters.AddWithValue("kAdi",txtk_Adi.Text);
                giris.Parameters.AddWithValue("kSifre",txtk_Sifre.Text);
                SqlDataReader dr=giris.ExecuteReader();
                if (dr.Read())
                {
                    MessageBox.Show("Giriş işlemi başarılı.");
                    AnaSayfaFormu frm=new AnaSayfaFormu();
                   

                    frm.ShowDialog();
                    this.Close();

                }
                else
                {
                    MessageBox.Show("Giriş işlemi başarısız.");
                }
            }
            else
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz");
            }
        }
    }
}
