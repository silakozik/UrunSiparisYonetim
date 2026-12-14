using BL;
using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UrunSiparisYonetim
{
    public partial class KullaniciYonetimi : Form
    {
        public KullaniciYonetimi()
        {
            InitializeComponent();
            ThemeManager.ApplyBaseTheme(this);
            this.Resize += KullaniciYonetimi_Resize;
            CenterControls();
        }

        private void KullaniciYonetimi_Resize(object sender, EventArgs e)
        {
            CenterControls();
        }

        private void CenterControls()
        {
            int margin = 12;
            int spacing = 16;
            int top = menuStrip1.Bottom + 8;

            int neededGroupWidth = groupBox1.Width;
            int neededGroupHeight = groupBox1.Height;
            foreach (Control control in groupBox1.Controls)
            {
                int right = control.Right + 16;
                int bottom = control.Bottom + 16;
                if (right > neededGroupWidth)
                    neededGroupWidth = right;
                if (bottom > neededGroupHeight)
                    neededGroupHeight = bottom;
            }
            groupBox1.Width = neededGroupWidth;
            groupBox1.Height = neededGroupHeight;

            int neededWidth = margin + 420 + spacing + groupBox1.Width + margin;
            int neededHeight = top + groupBox1.Height + margin;
            if (ClientSize.Width < neededWidth || ClientSize.Height < neededHeight)
            {
                ClientSize = new System.Drawing.Size(
                    Math.Max(ClientSize.Width, neededWidth),
                    Math.Max(ClientSize.Height, neededHeight));
            }

            int gridWidth = ClientSize.Width - margin - spacing - groupBox1.Width - margin;
            if (gridWidth < 420)
                gridWidth = 420;
            int gridHeight = ClientSize.Height - top - margin;
            if (gridHeight < groupBox1.Height)
                gridHeight = groupBox1.Height;

            gridKullanicilar.SetBounds(margin, top, gridWidth, gridHeight);
            groupBox1.Left = gridKullanicilar.Right + spacing;
            groupBox1.Top = top + Math.Max(0, (gridKullanicilar.Height - groupBox1.Height) / 2);
        }

        KullaniciManager manager = new KullaniciManager();

        void Yukle()
        {
            gridKullanicilar.DataSource = manager.GetAll();
            viewKullanicilar.PopulateColumns();
            KolonBaslik("Id", "No");
            KolonBaslik("KullaniciAdi", "Kullanıcı Adı");
            KolonBaslik("Sifre", "Şifre");
            KolonBaslik("Email", "E-posta");
            KolonBaslik("Adi", "Ad");
            KolonBaslik("Soyadi", "Soyad");
            KolonBaslik("Aktif", "Aktif");
        }
        void Temizle()
        {
            txtAdi.Text = string.Empty;
            txtEmail.Text = string.Empty;   
            txtKullaniciAdi.Text = string.Empty;    
            txtSifre.Text = string.Empty;   
            txtSoyadi.Text = string.Empty;
            cbDurum.Checked = false;
            lblId.Text = "0";
        }

        private void KullaniciYonetimi_Load(object sender, EventArgs e)
        {
            Yukle();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                var sonuc = manager.Add(
                new Kullanici
                {
                    Adi = txtAdi.Text,
                    Soyadi = txtSoyadi.Text,
                    Email = txtEmail.Text,
                    KullaniciAdi = txtKullaniciAdi.Text,    
                    Sifre = txtSifre.Text,  
                    Aktif = cbDurum.Checked
                }
                );
                if(sonuc > 0)
                {
                    Temizle();
                    Yukle();
                    MessageBox.Show("Kayıt Eklendi!");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Hata Oluştu! Kayıt Eklenemedi!");
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                var sonuc = manager.Update(
                new Kullanici
                {
                    Id = int.Parse(lblId.Text),
                    Adi = txtAdi.Text,
                    Soyadi = txtSoyadi.Text,
                    Email = txtEmail.Text,
                    KullaniciAdi = txtKullaniciAdi.Text,
                    Sifre = txtSifre.Text,
                    Aktif = cbDurum.Checked
                }
                );
                if (sonuc > 0)
                {
                    Temizle();
                    Yukle();
                    MessageBox.Show("Kayıt Güncellendi!");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Hata Oluştu! Kayıt Güncellenemedi!");
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (lblId.Text == "0")
                {
                    MessageBox.Show("Listeden Silinecek Kaydı Seçiniz!");
                }
                else
                {
                    var sonuc = manager.Delete(int.Parse(lblId.Text));
                    if (sonuc > 0)
                    {
                        Temizle();
                        Yukle();
                        MessageBox.Show("Kayıt Güncellendi!");
                    }
                }
            }
            catch (Exception)
            {

                MessageBox.Show("Hata Oluştu! Kayıt Silinemedi! ");
            }
        }

        private void viewKullanicilar_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            try
            {
                var kullanici = viewKullanicilar.GetFocusedRow() as Kullanici;
                if (kullanici == null)
                    return;

                lblId.Text = kullanici.Id.ToString();
                txtKullaniciAdi.Text = kullanici.KullaniciAdi;
                txtSifre.Text = kullanici.Sifre;
                txtEmail.Text = kullanici.Email;
                txtAdi.Text = kullanici.Adi;
                txtSoyadi.Text = kullanici.Soyadi;
                cbDurum.Checked = kullanici.Aktif;
            }
            catch (Exception)
            {
                MessageBox.Show("Kayıt Atanırken Hata Oluştu!");
            }
        }

        void KolonBaslik(string alan, string baslik)
        {
            var kolon = viewKullanicilar.Columns[alan];
            if (kolon != null)
                kolon.Caption = baslik;
        }

        private void kategoriYönetimiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            KategoriYonetimi kategoriYonetimi = new KategoriYonetimi();
            this.Close();
            kategoriYonetimi.ShowDialog();
        }

        private void markaYönetimiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MarkaYonetimi markaYonetimi = new MarkaYonetimi();
            this.Close();
            markaYonetimi.ShowDialog();
        }

        private void ürünYönetimiToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
