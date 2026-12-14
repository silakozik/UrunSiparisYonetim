using BL;
using Entities;
using System;
using System.Windows.Forms;

namespace UrunSiparisYonetim
{
    public partial class UrunYonetimi : Form
    {
        public UrunYonetimi()
        {
            InitializeComponent();
            ThemeManager.ApplyBaseTheme(this);
            this.Resize += UrunYonetimi_Resize;
            CenterControls();
        }

        private void UrunYonetimi_Resize(object sender, EventArgs e)
        {
            CenterControls();
        }

        private void CenterControls()
        {
            int spacing = 20;
            // Grid ve GroupBox'ın toplam genişliği
            int totalWidth = gridControl1.Width + spacing + groupBox1.Width;
            
            // Başlangıç X noktası
            int startX = (this.ClientSize.Width - totalWidth) / 2;
            
            // Sola yaslama kontrolü
            if (startX < 10) startX = 10;

            gridControl1.Left = startX;
            int dgvY = (this.ClientSize.Height - gridControl1.Height) / 2;
            if (dgvY < 40) dgvY = 40;
            gridControl1.Top = dgvY;

            groupBox1.Left = gridControl1.Right + spacing;
            groupBox1.Top = (this.ClientSize.Height - groupBox1.Height) / 2;
        }
        UrunManager manager =new UrunManager();
        KategoriManager kategoriManager = new KategoriManager();    
        MarkaManager markaManager = new MarkaManager(); 
        void Yukle()
        {
            gridControl1.DataSource = manager.GetAll();
            gridView1.PopulateColumns();
            KolonGizle("Kategori");
            KolonGizle("Marka");
            KolonBaslik("Id", "No");
            KolonBaslik("KategoriId", "Kategori No");
            KolonBaslik("MarkaId", "Marka No");
            KolonBaslik("UrunAdi", "Ürün Adı");
            KolonBaslik("Aciklama", "Açıklama");
            KolonBaslik("EklenmeTarihi", "Eklenme Tarihi");
            KolonBaslik("Aktif", "Aktif");
            KolonBaslik("UrunFiyati", "Ürün Fiyatı");
            KolonBaslik("Kdv", "KDV");
            KolonBaslik("StokMiktari", "Stok");
            KolonBaslik("Iskonto", "İskonto");
            KolonBaslik("ToptanFiyat", "Toptan Fiyat");
            cbUrunKategorisi.DataSource = kategoriManager.GetAll();
            cbUrunKategorisi.DisplayMember = "KategoriAdi";
            cbUrunKategorisi.ValueMember = "Id";
            cbUrunMarkasi.DataSource = markaManager.GetAll();
            cbUrunMarkasi.DisplayMember = "MarkaAdi";
            cbUrunMarkasi.ValueMember = "Id";
        }

        void Temizle()
        {
            txtIskonto.Text = string.Empty;
            txtKdv.Text = string.Empty;
            txtStokMiktari.Text = string.Empty;
            txtUrunAdi.Text = string.Empty;
            txtUrunFiyati.Text = string.Empty;  
            cbDurum.Checked = false;
            rtbUrunAciklamasi.Text = string.Empty;
            lblId.Text = "0";
            lblEklenmeTarihi.Text = string.Empty;
        }
        private void UrunYonetimi_Load(object sender, EventArgs e)
        {
            Yukle();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            // Temel doğrulamalar
            if (string.IsNullOrWhiteSpace(txtUrunAdi.Text))
            {
                MessageBox.Show("Ürün adı boş geçilemez!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUrunFiyati.Text))
            {
                MessageBox.Show("Ürün fiyatı boş geçilemez!");
                return;
            }

            if (cbUrunKategorisi.SelectedValue == null || cbUrunMarkasi.SelectedValue == null)
            {
                MessageBox.Show("Lütfen kategori ve marka seçiniz!");
                return;
            }

            // Sayısal alanları güvenli parse et
            if (!decimal.TryParse(txtUrunFiyati.Text, out decimal urunFiyati))
            {
                MessageBox.Show("Ürün fiyatı sayısal olmalıdır!");
                return;
            }

            int.TryParse(txtIskonto.Text, out int iskonto);          // Boş ise 0
            int.TryParse(txtKdv.Text, out int kdv);                   // Boş ise 0
            int.TryParse(txtStokMiktari.Text, out int stokMiktari);   // Boş ise 0

            try
            {
                var sonuc = manager.Add(
                    new Urun
                    {
                        UrunAdi = txtUrunAdi.Text.Trim(),
                        UrunFiyati = urunFiyati,
                        Aciklama = rtbUrunAciklamasi.Text,
                        Aktif = cbDurum.Checked,
                        EklenmeTarihi = DateTime.Now,
                        Iskonto = iskonto,
                        Kdv = kdv,
                        StokMiktari = stokMiktari,
                        ToptanFiyat = urunFiyati, // Toptan fiyatı şimdilik ürün fiyatı ile aynı
                        KategoriId = Convert.ToInt32(cbUrunKategorisi.SelectedValue),
                        MarkaId = Convert.ToInt32(cbUrunMarkasi.SelectedValue),
                    }
                    );

                if (sonuc > 0)
                {
                    Temizle();
                    Yukle();
                    MessageBox.Show("Kayıt Eklendi!");
                }
            }
            catch (Exception ex)
            {
                // Hata mesajını da göster ki sebebi görülebilsin
                MessageBox.Show("Hata Oluştu! Kayıt Eklenemedi!\nDetay: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUrunFiyati.Text))
            {
                MessageBox.Show("Ürün fiyatı boş geçilemez!");
                return;
            }

            if (!decimal.TryParse(txtUrunFiyati.Text, out decimal urunFiyati))
            {
                MessageBox.Show("Ürün fiyatı sayısal olmalıdır!");
                return;
            }

            int.TryParse(txtIskonto.Text, out int iskonto);
            int.TryParse(txtKdv.Text, out int kdv);
            int.TryParse(txtStokMiktari.Text, out int stokMiktari);

            try
            {
                int urunId = Convert.ToInt32(lblId.Text);
                if (urunId > 0)
                {
                    var sonuc = manager.Update(
                    new Urun
                    {
                        Id = urunId,
                        UrunAdi = txtUrunAdi.Text.Trim(),
                        UrunFiyati = urunFiyati,
                        Aciklama = rtbUrunAciklamasi.Text,
                        Aktif = cbDurum.Checked,
                        EklenmeTarihi = DateTime.Now,
                        Iskonto = iskonto,
                        Kdv = kdv,
                        StokMiktari = stokMiktari,
                        ToptanFiyat = urunFiyati,
                        KategoriId = Convert.ToInt32(cbUrunKategorisi.SelectedValue),
                        MarkaId = Convert.ToInt32(cbUrunMarkasi.SelectedValue),
                    }
                    );
                    if (sonuc > 0)
                    {
                        Temizle();
                        Yukle();
                        MessageBox.Show("Kayıt Güncellendi!");
                    }
                }
                else MessageBox.Show("Listeden Bir Ürün Seçiniz!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata Oluştu! Kayıt Güncellenemedi!\nDetay: " + ex.Message);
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
        
        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            try
            {
                var satir = gridView1.GetFocusedRow() as Urun;
                if (satir == null)
                    return;

                lblId.Text = satir.Id.ToString();
                var urun = manager.Get(satir.Id);
                if (urun != null)
                {
                    txtIskonto.Text = urun.Iskonto.ToString();
                    txtKdv.Text = urun.Kdv.ToString();
                    txtStokMiktari.Text = urun.StokMiktari.ToString();
                    txtUrunAdi.Text = urun.UrunAdi;
                    txtUrunFiyati.Text = urun.UrunFiyati.ToString();
                    rtbUrunAciklamasi.Text = urun.Aciklama;
                    cbDurum.Checked = urun.Aktif;
                    lblEklenmeTarihi.Text = urun.EklenmeTarihi.ToString();
                    cbUrunKategorisi.SelectedValue = urun.KategoriId;
                    cbUrunMarkasi.SelectedValue = urun.MarkaId;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Kayıt Atanırken Hata Oluştu!");
            }
        }

        void KolonGizle(string alan)
        {
            var kolon = gridView1.Columns[alan];
            if (kolon != null)
                kolon.Visible = false;
        }

        void KolonBaslik(string alan, string baslik)
        {
            var kolon = gridView1.Columns[alan];
            if (kolon != null)
                kolon.Caption = baslik;
        }

        private void cbDurum_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtUrunFiyati_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void markaYönetimiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MarkaYonetimi markaYonetimi = new MarkaYonetimi();
            this.Close();
            markaYonetimi.ShowDialog();
        }

        private void kategoriYönetimiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            KategoriYonetimi kategoriYonetimi = new KategoriYonetimi();
            this.Close();
            kategoriYonetimi.ShowDialog();
        }

        private void kullanıcıYönetimiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            KullaniciYonetimi kullaniciYonetimi = new KullaniciYonetimi();
            this.Close();
            kullaniciYonetimi.ShowDialog();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
