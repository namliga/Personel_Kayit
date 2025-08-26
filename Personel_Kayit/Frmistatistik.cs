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
    public partial class Frmistatistik: Form
    {
        public Frmistatistik()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=DJAN;Initial Catalog=PersonelVeriTabani;Integrated Security=True;");

        private void Frmistatistik_Load(object sender, EventArgs e)
        {
            // Toplam Personel Sayısı

            baglanti.Open();

            SqlCommand Komut1 = new SqlCommand("Select Count (*) From Tbl_Personel", baglanti);
            SqlDataReader dr1 = Komut1.ExecuteReader();

            while (dr1.Read())
            {
                LblToplamPersonel.Text = dr1[0].ToString();
            }

            baglanti.Close();

            //Evli Personel Sayısı

            baglanti.Open();

            SqlCommand Komut2 = new SqlCommand("Select Count (*) From Tbl_Personel Where Perdurum=1", baglanti);
            SqlDataReader dr2 = Komut2.ExecuteReader();
            while (dr2.Read())
            {
                LblEvliPersonel.Text = dr2[0].ToString();
            }

            baglanti.Close();

            //Bekar Personel Sayısı

            baglanti.Open();

            SqlCommand Komut3 = new SqlCommand("Select Count (*) From Tbl_Personel Where Perdurum=0", baglanti);
            SqlDataReader dr3 = Komut3.ExecuteReader();
            while (dr3.Read())
            {
                LblBekarPersonel.Text = dr3[0].ToString();
            }

            baglanti.Close();

            //Şehir Sayısı

            baglanti.Open();

            SqlCommand Komut4 = new SqlCommand("Select Count (Distinct (Persehir)) from Tbl_Personel",baglanti);
            SqlDataReader dr4 = Komut4.ExecuteReader();
            while (dr4.Read())
            {
                LblSehirSayisi.Text = dr4[0].ToString();
            }

            baglanti.Close();

            // Toplam Maaş

            baglanti.Open();

            SqlCommand Komut5 = new SqlCommand("Select Sum(PerMaas) from Tbl_Personel", baglanti);
            SqlDataReader dr5 = Komut5.ExecuteReader();
            while (dr5.Read())
            {
                LblToplamMaas.Text = dr5[0].ToString();
            }

            baglanti.Close();

            //Ortalama Maaş

            baglanti.Open();

            SqlCommand Komut6 = new SqlCommand("Select Avg(PerMaas) from Tbl_Personel", baglanti);
            SqlDataReader dr6 = Komut6.ExecuteReader();
            while (dr6.Read())
            {
                LblOrtalamaMaas.Text = dr6[0].ToString();
            }

            baglanti.Close();
        }
    }
}
