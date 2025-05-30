using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Hasta_Takip_Sistemi
{
    public partial class AnaSayfaFormu : Form
    {
        public AnaSayfaFormu()
        {
            InitializeComponent();
        }
        frmSqlBaglanti bgl=new frmSqlBaglanti();
        private void AnaSayfaFormu_Load(object sender, EventArgs e)
        {
            Listele();
            durumDoldur();
            bolumDoldur();
        }
        private void Listele()
        {
            SqlCommand liste= new SqlCommand("listele",bgl.baglan());
            SqlDataAdapter da=new SqlDataAdapter(liste);
            DataTable dt=new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

        }
        

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }
        private void durumDoldur()
        {
            SqlCommand durum = new SqlCommand("durumDoldur", bgl.baglan());
            SqlDataAdapter da=new SqlDataAdapter(durum);
            DataTable dt=new DataTable();
            da.Fill(dt);
            txtDurum.DataSource = dt;
            txtDurum.DisplayMember = "durumAd";
            txtDurum.ValueMember = "durumID";
        }
        private void bolumDoldur()
        {
            SqlCommand bolum = new SqlCommand("bolumDoldur", bgl.baglan());
            SqlDataAdapter da = new SqlDataAdapter(bolum);
            DataTable dt = new DataTable();
            da.Fill(dt);
            txtBolum.DataSource = dt;
            txtBolum.DisplayMember = "bolumAd";
            txtBolum.ValueMember = "bolumID";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen=dataGridView1.SelectedCells[0].RowIndex;
            txtID.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            txtAd.Text= dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            txtSoyad.Text= dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            txtTC.Text= dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            txtTelefon.Text= dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            txtYas.Text= dataGridView1.Rows[secilen].Cells[5].Value.ToString();
            txtCinsiyet.Text= dataGridView1.Rows[secilen].Cells[6].Value.ToString();
            txtSikayet.Text= dataGridView1.Rows[secilen].Cells[7].Value.ToString();
            txtTarih.Text= dataGridView1.Rows[secilen].Cells[8].Value.ToString();
            txtDurum.SelectedValue= dataGridView1.Rows[secilen].Cells[9].Value.ToString();
            txtBolum.SelectedValue= dataGridView1.Rows[secilen].Cells[10].Value.ToString();
            lblEx.Text= dataGridView1.Rows[secilen].Cells[11].Value.ToString();
        }

        private void rbEvet_CheckedChanged(object sender, EventArgs e)
        {
            if(rbEvet.Checked==true)
            {
                lblEx.Text = "True";
            }
            else
            {
                lblEx.Text = "False";
            }
        }
        
        private void lblEx_TextChanged(object sender, EventArgs e)
        {
            if(lblEx.Text=="True")
            {
               rbEvet.Checked = true;
            }
            else
            {
                rbHayir.Checked = true;
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if(txtAd.Text!=""&&txtBolum.Text!=""&&txtCinsiyet.Text!=""&&txtDurum.Text!=""&&txtSikayet.Text!=""&&txtSoyad.Text!=""&&
               txtTC.Text!=""&&txtTelefon.Text!=""&&txtYas.Text!="")
            {
                kaydet();
            }
            else
            {
                MessageBox.Show("Lütfen ilgili tüm alanları doldurunuz!","Kayıt Başarısız",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
        private void kaydet()
        {
            SqlCommand kaydet = new SqlCommand("kaydet",bgl.baglan());
            kaydet.CommandType = CommandType.StoredProcedure;
            kaydet.Parameters.AddWithValue("ad",txtAd.Text);
            kaydet.Parameters.AddWithValue("soyad",txtSoyad.Text);
            kaydet.Parameters.AddWithValue("tc",txtTC.Text);
            kaydet.Parameters.AddWithValue("tel",txtTelefon.Text);
            kaydet.Parameters.AddWithValue("yas",int.Parse(txtYas.Text));
            kaydet.Parameters.AddWithValue("cins",txtCinsiyet.Text);
            kaydet.Parameters.AddWithValue("sikayet",txtSikayet.Text);
            kaydet.Parameters.AddWithValue("tarih",DateTime.Now);
            kaydet.Parameters.AddWithValue("durum",txtDurum.SelectedValue);
            kaydet.Parameters.AddWithValue("bolum",txtBolum.SelectedValue);
            if (lblEx.Text == "True")
            {
                kaydet.Parameters.AddWithValue("ex", 1);
            }
            else
            {
                kaydet.Parameters.AddWithValue("ex", 0);
            }
            kaydet.ExecuteNonQuery();
            MessageBox.Show("Kayıt başarıyla eklendi","Kayıt başarılı",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            sil();
        }
        private void sil()
        {
            DialogResult dr = MessageBox.Show($"{txtID.Text} numaralı kayıt silinecek emin misin ?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                SqlCommand sil = new SqlCommand("sil", bgl.baglan());
                sil.CommandType = CommandType.StoredProcedure;
                sil.Parameters.AddWithValue("id", int.Parse(txtID.Text));
                sil.ExecuteNonQuery();
                MessageBox.Show("Başarıyla kayıt silindi.");
                Listele();
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show($"{txtID.Text} numaralı kayıt silinecek emin misin ?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                guncelle();
            }
        }
        private void guncelle()
        {
            SqlCommand guncelle = new SqlCommand("guncelle", bgl.baglan());
            guncelle.CommandType = CommandType.StoredProcedure;
            guncelle.Parameters.AddWithValue ("id", int.Parse(txtID.Text.Trim()));
            guncelle.Parameters.AddWithValue("ad", txtAd.Text);
            guncelle.Parameters.AddWithValue("soyad", txtSoyad.Text);
            guncelle.Parameters.AddWithValue("tc", txtTC.Text);
            guncelle.Parameters.AddWithValue("tel", txtTelefon.Text);
            guncelle.Parameters.AddWithValue("yas", int.Parse(txtYas.Text));
            guncelle.Parameters.AddWithValue("cins", txtCinsiyet.Text);
            guncelle.Parameters.AddWithValue("sikayet", txtSikayet.Text);
            guncelle.Parameters.AddWithValue("tarih", DateTime.Now);
            guncelle.Parameters.AddWithValue("durum", txtDurum.SelectedValue);
            guncelle.Parameters.AddWithValue("bolum", txtBolum.SelectedValue);
            if (lblEx.Text == "True")
            {
                guncelle.Parameters.AddWithValue("ex", 1);
            }
            else
            {
                guncelle.Parameters.AddWithValue("ex", 0);
            }
            guncelle.ExecuteNonQuery();
            MessageBox.Show("Güncelleme başarılı ", "Güncelleme başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void temizle()
        {
            txtAd.Text = "";
            txtBolum.Text = "";
            txtCinsiyet.Text = "";
            txtDurum.Text = "";
            txtID.Text = "";
            txtSikayet.Text = "";
            txtSoyad.Text = "";
            txtTarih.Text = "";
            txtTC.Text = "";
            txtTelefon.Text = "";
            txtYas.Text = "";
            rbHayir.Checked = false;
            rbEvet.Checked = false;
            lblEx.Text = "False";
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            temizle();
        }

        private void btnİstatistik_Click(object sender, EventArgs e)
        {
            IstatistikFormu fr=new IstatistikFormu();
            fr.Show();
        }
    }
}
