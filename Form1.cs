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
namespace WindowsFormsApp1 { 
public partial class Form1 : Form
    {
        SqlConnection baglanti = new SqlConnection(
        @"Server=.\SQLEXPRESS;
        Database=SporSalonuAdiminPanel;
        Trusted_Connection=True;");
        public Form1()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
           Form2 frm = new Form2();
           frm.Show();
           this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            baglanti.Open();

            SqlCommand komut = new SqlCommand(
            "SELECT * FROM [dbo].[Giriş_Ve_Admin_Kayit] " +
            "WHERE AdminAd=@ad AND AdminSifre=@sifre",
            baglanti);

            komut.Parameters.AddWithValue("@ad", textBox1.Text);
            komut.Parameters.AddWithValue("@sifre", textBox2.Text);

            SqlDataReader dr = komut.ExecuteReader();

            if (dr.Read())
            {
                Form3 frm = new Form3();
                frm.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı giriş");
            }

            baglanti.Close();

        }

    private void Form1_Load(object sender, EventArgs e)
    {

    }
}
}
