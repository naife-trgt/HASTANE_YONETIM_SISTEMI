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
using System.Data.SqlClient;

namespace Hasta_Takip_Sistemi
{
    public partial class IstatistikFormu : Form
    {
        public IstatistikFormu()
        {
            InitializeComponent();
        }
        frmSqlBaglanti bgl=new frmSqlBaglanti();
        private void IstatistikFormu_Load(object sender, EventArgs e)
        {
            toplamHasta();
            yasOrtalama();
            erkekHastaSayisi();
            kadinHastaSayisi();
            exHastaSayisi();
        }
        private void toplamHasta()
        {
            SqlCommand toplam=new SqlCommand("select count(*) from tbl_HastaBilgi",bgl.baglan());
            SqlDataReader dr=toplam.ExecuteReader();
            while (dr.Read())
            {

                lblToplamHasta.Text = dr[0].ToString();
            }
        }

        private void yasOrtalama()
        {
            SqlCommand yasortalama = new SqlCommand("select avg(hYas)  from tbl_HastaBilgi", bgl.baglan());
            SqlDataReader dr = yasortalama.ExecuteReader();
            while (dr.Read())
            {

                lblYas.Text = dr[0].ToString();
            }
        }
        private void erkekHastaSayisi()
        {
            SqlCommand erkek=new SqlCommand("select count (*) from tbl_HastaBilgi where hCinsiyet='Erkek'",bgl.baglan());
            SqlDataReader dr = erkek.ExecuteReader();
            while (dr.Read())
            {

                lblErkek.Text = dr[0].ToString();
            }
        }
        private void kadinHastaSayisi()
        {
            SqlCommand kadın = new SqlCommand("select count (*) from tbl_HastaBilgi where hCinsiyet='Kadın'", bgl.baglan());
            SqlDataReader dr = kadın.ExecuteReader();
            while (dr.Read())
            {

                lblKadın.Text = dr[0].ToString();
            }
        }
        private void exHastaSayisi()
        {
            SqlCommand ex = new SqlCommand("select count (*) from tbl_HastaBilgi where hExMi=1", bgl.baglan());
            SqlDataReader dr = ex.ExecuteReader();
            while (dr.Read())
            {

                lblExSayisi.Text = dr[0].ToString();
            }
        }
    }
}
