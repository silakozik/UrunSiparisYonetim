using BL;
using Entities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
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

            gridControl1.SetBounds(margin, top, gridWidth, gridHeight);
            groupBox1.Left = gridControl1.Right + spacing;
            groupBox1.Top = top + Math.Max(0, (gridControl1.Height - groupBox1.Height) / 2);
        }
        UrunManager manager =new UrunManager();
        KategoriManager kategoriManager = new KategoriManager();    
        MarkaManager markaManager = new MarkaManager();
        string secilenResimKaynakYolu;
        string mevcutResimYolu;
        bool gorselKaldirildi;
        void Yukle()
        {
            gridControl1.DataSource = manager.GetAll();
            gridView1.PopulateColumns();
            KolonGizle("Kategori");
            KolonGizle("Marka");
            KolonGizle("ResimYolu");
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
            secilenResimKaynakYolu = null;
            mevcutResimYolu = null;
            gorselKaldirildi = false;
            GorselGoster(null);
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
                        ResimYolu = ResmiKaydet(),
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
                        ResimYolu = GuncelResimYolu(),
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
            SeciliUrunuYukle();
        }

        void SeciliUrunuYukle()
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
                    secilenResimKaynakYolu = null;
                    mevcutResimYolu = urun.ResimYolu;
                    gorselKaldirildi = false;
                    GorselGoster(urun.ResimYolu);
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

        AiServis aiServis = new AiServis();

        private async void btnAiAra_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAiSoru.Text))
            {
                Yukle();
                txtAiCevap.Text = "Arama kutusu boş. Tüm ürünler gösterildi.";
                return;
            }

            btnAiAra.Enabled = false;
            txtAiCevap.Text = "Aranıyor...";
            try
            {
                var urunler = manager.GetAll();
                var liste = new StringBuilder();
                foreach (var urun in urunler)
                {
                    liste.Append(urun.Id).Append(" | ")
                        .Append(urun.UrunAdi).Append(" | ")
                        .Append(urun.UrunFiyati).Append(" | stok ")
                        .Append(urun.StokMiktari).Append(" | ")
                        .Append(urun.Aciklama).AppendLine();
                }

                string istek =
                    "Aşağıdaki ürün listesinden kullanıcının isteğine uyan ürünlerin yalnızca Id değerlerini virgülle ayırarak yaz. " +
                    "Başka açıklama yazma. Uyan ürün yoksa 0 yaz.\r\n" +
                    "İstek: " + txtAiSoru.Text.Trim() + "\r\n" +
                    "Ürünler:\r\n" + liste;

                string cevap = await aiServis.Sor(istek);
                var idler = new List<int>();
                foreach (Match eslesme in Regex.Matches(cevap, @"\d+"))
                {
                    int id;
                    if (int.TryParse(eslesme.Value, out id) && id > 0 && !idler.Contains(id))
                        idler.Add(id);
                }

                var bulunan = urunler.Where(u => idler.Contains(u.Id)).ToList();
                gridControl1.DataSource = bulunan;
                gridView1.PopulateColumns();
                KolonGizle("Kategori");
                KolonGizle("Marka");
                KolonGizle("ResimYolu");
                KolonBaslik("Id", "No");
                KolonBaslik("UrunAdi", "Ürün Adı");
                KolonBaslik("UrunFiyati", "Ürün Fiyatı");
                KolonBaslik("StokMiktari", "Stok");
                txtAiCevap.Text = bulunan.Count + " ürün bulundu.";
            }
            catch (Exception ex)
            {
                txtAiCevap.Text = ex.Message;
            }
            finally
            {
                btnAiAra.Enabled = true;
            }
        }

        private async void btnAiOzet_Click(object sender, EventArgs e)
        {
            if (lblId.Text == "0")
            {
                txtAiCevap.Text = "Önce listeden bir ürün seçin.";
                return;
            }

            btnAiOzet.Enabled = false;
            txtAiCevap.Text = "Özetleniyor...";
            try
            {
                string istek =
                    "Bu ürün açıklamasını Türkçe, en fazla iki cümlelik kısa bir satış özeti olarak yaz. Başka bir şey yazma.\r\n" +
                    "Ürün: " + txtUrunAdi.Text + "\r\n" +
                    "Açıklama: " + rtbUrunAciklamasi.Text;
                txtAiCevap.Text = await aiServis.Sor(istek);
            }
            catch (Exception ex)
            {
                txtAiCevap.Text = ex.Message;
            }
            finally
            {
                btnAiOzet.Enabled = true;
            }
        }

        private void btnGorselSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Ürün görseli seç";
                dialog.Filter = "Görsel dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                secilenResimKaynakYolu = dialog.FileName;
                gorselKaldirildi = false;
                GorselGoster(secilenResimKaynakYolu);
            }
        }

        private void btnGorselKaldir_Click(object sender, EventArgs e)
        {
            secilenResimKaynakYolu = null;
            mevcutResimYolu = null;
            gorselKaldirildi = true;
            GorselGoster(null);
        }

        string ResmiKaydet()
        {
            if (string.IsNullOrWhiteSpace(secilenResimKaynakYolu) || !File.Exists(secilenResimKaynakYolu))
                return null;

            string klasor = Path.Combine(Application.StartupPath, "UrunResimleri");
            Directory.CreateDirectory(klasor);
            string dosyaAdi = Guid.NewGuid().ToString("N") + Path.GetExtension(secilenResimKaynakYolu);
            string hedef = Path.Combine(klasor, dosyaAdi);
            File.Copy(secilenResimKaynakYolu, hedef, true);
            return Path.Combine("UrunResimleri", dosyaAdi);
        }

        string GuncelResimYolu()
        {
            if (gorselKaldirildi)
                return null;
            if (!string.IsNullOrWhiteSpace(secilenResimKaynakYolu))
                return ResmiKaydet();
            return mevcutResimYolu;
        }

        void GorselGoster(string yol)
        {
            if (pbUrunResim.Image != null)
            {
                pbUrunResim.Image.Dispose();
                pbUrunResim.Image = null;
            }

            string tamYol = TamResimYolu(yol);
            if (string.IsNullOrWhiteSpace(tamYol) || !File.Exists(tamYol))
                return;

            using (FileStream stream = new FileStream(tamYol, FileMode.Open, FileAccess.Read))
            using (Image image = Image.FromStream(stream))
            {
                pbUrunResim.Image = new Bitmap(image);
            }
        }

        string TamResimYolu(string yol)
        {
            if (string.IsNullOrWhiteSpace(yol))
                return null;
            if (Path.IsPathRooted(yol))
                return yol;
            return Path.Combine(Application.StartupPath, yol);
        }
    }
}
