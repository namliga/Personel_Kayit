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

namespace Personel_Kayit
{
    public partial class FrmGrafikler: Form
    {
        public FrmGrafikler()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=DJAN;Initial Catalog=PersonelVeriTabani;Integrated Security=True;");

        private void FrmGrafikler_Load(object sender, EventArgs e)
        {
            // Grafik1 - Şehirler ve sayısı
            baglanti.Open();
            SqlCommand KomutG1 = new SqlCommand("Select Persehir,Count(*) From Tbl_Personel Group by PerSehir", baglanti);
            SqlDataReader Dr1 = KomutG1.ExecuteReader();
            while (Dr1.Read())
            {
                chart1.Series["Sehirler"].Points.AddXY(Dr1[0], Dr1[1]);
            }
            baglanti.Close();

            // Mesleklere göre ortalama maaşlar

            baglanti.Open();

            SqlCommand KomutG2 = new SqlCommand("Select PerMeslek,Avg(Permaas) From Tbl_Personel Group by Permeslek", baglanti);
            SqlDataReader Dr2 = KomutG2.ExecuteReader();
            while (Dr2.Read())
            {
                chart2.Series["Meslek-Maas"].Points.AddXY(Dr2[0], Dr2[1]);
            }

            baglanti.Close();
        }
    }
}
