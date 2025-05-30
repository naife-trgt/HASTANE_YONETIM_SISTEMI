using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
namespace Hasta_Takip_Sistemi
{
    internal class frmSqlBaglanti
    {
        string adres = @"Data Source=NAIFE\SQLEXPRESS01;Initial Catalog=db_HastaneYonetim;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        public SqlConnection baglan()
        {
            SqlConnection baglanti=new SqlConnection(adres);
            baglanti.Open();
            return baglanti;    
        }
    }
}
