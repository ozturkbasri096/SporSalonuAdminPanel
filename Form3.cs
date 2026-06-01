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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace WindowsFormsApp1
{
    public partial class Form3 : Form
    {
        SqlConnection baglanti = new SqlConnection(
        @"Server=.\SQLEXPRESS;
        Database=SporSalonuAdiminPanel;
        Trusted_Connection=True;");

        void Listele()
        {
            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Uyeler", baglanti);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;

            dataGridView1.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;
        }
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            Listele();
        }
        //UYE KAYIT 
        private void button1_Click(object sender, EventArgs e)
        {
            baglanti.Open();

            SqlCommand komut = new SqlCommand(
            "INSERT INTO Uyeler " +
            "(UyeAd,UyeSoyad,Cinsiyet,Telefon,DogumTarihi,Kilo,Boy,BaslangicTarihi,BitisTarihi) " +
            "VALUES (@ad,@soyad,@cinsiyet,@telefon,@dogum,@kilo,@boy,@baslangic,@bitis)",
            baglanti);

            komut.Parameters.AddWithValue("@ad", textuyead.Text);
            komut.Parameters.AddWithValue("@soyad", textsoyad.Text);

            string cinsiyet = "";

            if (radioButton1.Checked)
            {
                cinsiyet = "Erkek";
            }
            else if (radioButton2.Checked)
            {
                cinsiyet = "Kadın";
            }

            komut.Parameters.AddWithValue("@cinsiyet", cinsiyet);

            komut.Parameters.AddWithValue("@telefon", maskedTextBoxtelefon.Text);

            komut.Parameters.AddWithValue("@dogum",Convert.ToDateTime(maskedTextBoxdoğum.Text));

            komut.Parameters.AddWithValue("@kilo", textkilo.Text);
            komut.Parameters.AddWithValue("@boy", textboy.Text);

            komut.Parameters.AddWithValue("@baslangic",dateTimePickerbaşlangıç.Value);

            komut.Parameters.AddWithValue("@bitis",dateTimePickerbitiş.Value);

            komut.ExecuteNonQuery();

            baglanti.Close();

            Listele();

            MessageBox.Show( "Kayıt Eklendi", "Bilgi",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
        //TEMİZLEME BUTTONU
        private void button4_Click(object sender, EventArgs e)
        {
            textuyead.Text = "";
            textsoyad.Text = "";
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            maskedTextBoxtelefon.Text = "";
            maskedTextBoxdoğum.Text = "";
            textkilo.Text = "";
            textboy.Text = "";
            dateTimePickerbaşlangıç.Value = DateTime.Now;
            dateTimePickerbitiş.Value = DateTime.Now;
            dateTimePickerbaşlangıç.Text = "";
            dateTimePickerbitiş.Text = "";

            textuyead.Focus();
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textuyeid.Text =dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();

            textuyead.Text =dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();

            textsoyad.Text =dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();

            string cinsiyet =dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();

            if (cinsiyet == "Erkek")
            {
                radioButton1.Checked = true;
            }
            else
            {
                radioButton2.Checked = true;
            }

            maskedTextBoxtelefon.Text =dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();

            maskedTextBoxdoğum.Text =dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();

            textkilo.Text =dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();

            textboy.Text =dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();

            dateTimePickerbaşlangıç.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[8].Value);

            dateTimePickerbitiş.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[9].Value);
        }
        //UYE GUNCELLEME 
        private void button2_Click(object sender, EventArgs e)
        {
            baglanti.Open();

            SqlCommand komut = new SqlCommand(
            "UPDATE Uyeler SET " +
            "UyeAd=@ad," +
            "UyeSoyad=@soyad," +
            "Cinsiyet=@cinsiyet," +
            "Telefon=@telefon," +
            "DogumTarihi=@dogum," +
            "Kilo=@kilo," +
            "Boy=@boy," +
            "BaslangicTarihi=@baslangic," +
            "BitisTarihi=@bitis " +
            "WHERE UyeID=@id",
            baglanti);

            komut.Parameters.AddWithValue("@id", textuyeid.Text);
            komut.Parameters.AddWithValue("@ad", textuyead.Text);
            komut.Parameters.AddWithValue("@soyad", textsoyad.Text);

            string cinsiyet = "";

            if (radioButton1.Checked)
            {
                cinsiyet = "Erkek";
            }
            else
            {
                cinsiyet = "Kadın";
            }

            komut.Parameters.AddWithValue("@cinsiyet", cinsiyet);
            komut.Parameters.AddWithValue("@telefon", maskedTextBoxtelefon.Text);

            komut.Parameters.AddWithValue("@dogum", Convert.ToDateTime(maskedTextBoxdoğum.Text));

            komut.Parameters.AddWithValue("@kilo",Convert.ToDouble(textkilo.Text));

            komut.Parameters.AddWithValue("@boy",Convert.ToDouble(textboy.Text));

            komut.Parameters.AddWithValue("@baslangic",dateTimePickerbaşlangıç.Value);

            komut.Parameters.AddWithValue("@bitis",dateTimePickerbitiş.Value);

            komut.ExecuteNonQuery();

            baglanti.Close();

            Listele();

            MessageBox.Show("Üye Güncellendi");
        }
        void Temizle()
        {
            textuyeid.Text = "";
            textuyead.Text = "";
            textsoyad.Text = "";

            radioButton1.Checked = false;
            radioButton2.Checked = false;

            maskedTextBoxtelefon.Text = "";
            maskedTextBoxdoğum.Text = "";

            textkilo.Text = "";
            textboy.Text = "";

            dateTimePickerbaşlangıç.Value = DateTime.Now;
            dateTimePickerbitiş.Value = DateTime.Now;

            dateTimePickerbaşlangıç.Text = "";
            dateTimePickerbitiş.Text = "";

            textuyead.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            baglanti.Open();

            SqlCommand komut = new SqlCommand(
            "DELETE FROM Uyeler WHERE UyeID=@id",
            baglanti);

            komut.Parameters.AddWithValue("@id",textuyeid.Text);

            komut.ExecuteNonQuery();

            baglanti.Close();

            Listele();

            Temizle();

            MessageBox.Show("Üye Silindi");
        }
        //BOY KİLO İNDEKS
        private void button5_Click(object sender, EventArgs e)
        {
            double kilo = Convert.ToDouble(textkilo.Text);

            double boy = Convert.ToDouble(textboy.Text);

            boy = boy / 100;

            double vki = kilo / (boy * boy);

            VKİ.Text = vki.ToString("0.00");

            if (vki < 18.5)
            {
                VKİDURUM.Text = "Zayıf";
            }
            else if (vki < 25)
            {
                VKİDURUM.Text = "Normal";
            }
            else if (vki < 30)
            {
                VKİDURUM.Text = "Fazla Kilolu";
            }
            else
            {
                VKİDURUM.Text = "Obez";
            }
        }

        private void ÇIKIŞ_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Uygulamadan çıkmak istiyor musunuz?","Çıkış"
                ,MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
