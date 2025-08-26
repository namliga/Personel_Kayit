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
    public partial class FrmGiris: Form
    {
        public FrmGiris()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=DJAN;Initial Catalog=PersonelVeriTabani;Integrated Security=True;");

        private void BtnGirisYap_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand Komut = new SqlCommand("Select * From Tbl_Yonetici where Kullaniciad =@p1 and sifre =@p2", baglanti);
            Komut.Parameters.AddWithValue("@p1", TxtKullaniciAd.Text);
            Komut.Parameters.AddWithValue("@p2", TxtSifre.Text);
            SqlDataReader dr = Komut.ExecuteReader();
            if (dr.Read())
            {
                FrmAnaForm frm = new FrmAnaForm();
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı Kullanıcı Adı ya da Şifre");
                TxtSifre.Clear();
            }
            baglanti.Close();
        }
    }
}
