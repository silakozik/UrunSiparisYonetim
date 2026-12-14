using BL;
using Entities;
using System;
using System.Windows.Forms;

namespace UrunSiparisYonetim
{
    public partial class KategoriYonetimi : Form
    {
        public KategoriYonetimi()
        {
            InitializeComponent();
            ThemeManager.ApplyBaseTheme(this);
            this.Resize += KategoriYonetimi_Resize;
            CenterControls();
        }

        private void KategoriYonetimi_Resize(object sender, EventArgs e)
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

            gridKategoriler.SetBounds(margin, top, gridWidth, gridHeight);
            groupBox1.Left = gridKategoriler.Right + spacing;
            groupBox1.Top = top + Math.Max(0, (gridKategoriler.Height - groupBox1.Height) / 2);
        }

        KategoriManager manager = new KategoriManager();

        void Yukle()
        {
            gridKategoriler.DataSource = manager.GetAll();
            viewKategoriler.PopulateColumns();
            KolonBaslik("Id", "No");
            KolonBaslik("KategoriAdi", "Kategori Adı");
            KolonBaslik("Aciklamasi", "Açıklama");
            KolonBaslik("EklenmeTarihi", "Eklenme Tarihi");
            KolonBaslik("Aktif", "Aktif");
        }

        void Temizle()
        {
            txtKategoriAdi.Text = string.Empty;
            txtKategoriAciklamasi.Text = string.Empty;  
            lblEklenmeTarihi.Text = string.Empty;   
            lblId.Text = "0";
            cbDurum.Checked = false;
        }

        private void KategoriYonetimi_Load(object sender, EventArgs e)
        {
            Yukle();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                var sonuc = manager.Add(
                    new Kategori 
                    {
                        KategoriAdi = txtKategoriAdi.Text,
                        Aciklamasi = txtKategoriAciklamasi.Text,
                        Aktif = cbDurum.Checked,
                        EklenmeTarihi = DateTime.Now,
                    }
                    );
                if(sonuc > 0)
                {
                    Temizle();
                    Yukle();
                    MessageBox.Show("Kayıt Eklendi!");
                }
            }
            catch (Exception hata)
            {

                MessageBox.Show("Hata Oluştu! Kayıt Eklenemedi!n\\Boş Alan Bırakmadan Tekrar Deneyin! ");
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                var sonuc = manager.Update(
                    new Kategori
                    {
                        Id = int.Parse(lblId.Text),
                        KategoriAdi = txtKategoriAdi.Text,
                        Aciklamasi = txtKategoriAciklamasi.Text,
                        Aktif = cbDurum.Checked,
                        EklenmeTarihi = Convert.ToDateTime(lblEklenmeTarihi.Text),  
                    }
                    );
                if (sonuc > 0)
                {
                    Temizle();
                    Yukle();
                    MessageBox.Show("Kayıt Güncellendi!");
                }
            }
            catch (Exception hata)
            {

                MessageBox.Show("Hata Oluştu! Kayıt Güncellenemedi!n\\Boş Alan Bırakmadan Tekrar Deneyin! ");
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if(lblId.Text == "0")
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

        private void viewKategoriler_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            try
            {
                var kategori = viewKategoriler.GetFocusedRow() as Kategori;
                if (kategori == null)
                    return;

                lblId.Text = kategori.Id.ToString();
                txtKategoriAdi.Text = kategori.KategoriAdi;
                txtKategoriAciklamasi.Text = kategori.Aciklamasi;
                lblEklenmeTarihi.Text = kategori.EklenmeTarihi.ToString();
                cbDurum.Checked = kategori.Aktif;
            }
            catch (Exception)
            {
                MessageBox.Show("Kayıt Atanırken Hata Oluştu!");
            }
        }

        void KolonBaslik(string alan, string baslik)
        {
            var kolon = viewKategoriler.Columns[alan];
            if (kolon != null)
                kolon.Caption = baslik;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void markaYönetimiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MarkaYonetimi markaYonetimi = new MarkaYonetimi();  
            this.Close();   
            markaYonetimi.ShowDialog(); 
        }

        private void kullanıcıYönetimiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            KullaniciYonetimi kullaniciYonetimi = new KullaniciYonetimi();
            this.Close();
            kullaniciYonetimi.ShowDialog();
        }
    }
}

