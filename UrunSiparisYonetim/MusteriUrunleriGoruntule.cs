using BL;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UrunSiparisYonetim
{
    public partial class MusteriUrunleriGoruntule : Form
    {
        private Musteri _musteri;
        private UrunManager _urunManager;
        private KategoriManager _kategoriManager;
        private MarkaManager _markaManager;

        public MusteriUrunleriGoruntule(Musteri musteri)
        {
            InitializeComponent();
            _musteri = musteri;
            _urunManager = new UrunManager();
            _kategoriManager = new KategoriManager();
            _markaManager = new MarkaManager();
            
            ThemeManager.ApplyBaseTheme(this);
            this.Resize += MusteriUrunleriGoruntule_Resize;
            CenterControls();
            
            Yukle();
        }

        private void MusteriUrunleriGoruntule_Resize(object sender, EventArgs e)
        {
            CenterControls();
        }

        private void CenterControls()
        {
            int spacing = 15;
            // Toplam içerik yüksekliği
            int totalHeight = groupBox1.Height + spacing + gridUrunler.Height + spacing + btnKapat.Height;
            int startY = (this.ClientSize.Height - totalHeight) / 2;
            if (startY < 10) startY = 10;

            // X Ekseninde Ortalama
            int startX_Group = (this.ClientSize.Width - groupBox1.Width) / 2;
            int startX_Grid = (this.ClientSize.Width - gridUrunler.Width) / 2;
            
            // Konumlandırma
            groupBox1.Location = new System.Drawing.Point(startX_Group, startY);
            
            gridUrunler.Location = new System.Drawing.Point(startX_Grid, groupBox1.Bottom + spacing);
            
            btnKapat.Location = new System.Drawing.Point(gridUrunler.Right - btnKapat.Width, gridUrunler.Bottom + spacing);
        }

        void Yukle()
        {
            // Sadece aktif ürünleri göster
            var aktifUrunler = _urunManager.GetAll(u => u.Aktif == true)
                .OrderBy(u => u.UrunAdi)
                .ToList();

            // Grid için özel bir liste oluştur
            var urunListesi = aktifUrunler.Select(u => new
            {
                u.Id,
                u.UrunAdi,
                Kategori = u.Kategori?.KategoriAdi ?? "Bilinmiyor",
                Marka = u.Marka?.MarkaAdi ?? "Bilinmiyor",
                u.UrunFiyati,
                u.Kdv,
                u.StokMiktari,
                u.Aciklama
            }).ToList();

            gridUrunler.DataSource = urunListesi;

            KolonlariAyarla();

            // Filtreleme için kategori ve marka combobox'larını doldur
            var kategoriler = _kategoriManager.GetAll(k => k.Aktif == true);
            cbKategoriFiltre.DataSource = kategoriler;
            cbKategoriFiltre.DisplayMember = "KategoriAdi";
            cbKategoriFiltre.ValueMember = "Id";
            cbKategoriFiltre.SelectedIndex = -1;

            // MarkaManager Repository'den türemediği için GetAll() kullanıp LINQ ile filtreleme yapıyoruz
            var tumMarkalar = _markaManager.GetAll();
            var aktifMarkalar = tumMarkalar.Where(m => m.Aktif == true).ToList();
            cbMarkaFiltre.DataSource = aktifMarkalar;
            cbMarkaFiltre.DisplayMember = "MarkaAdi";
            cbMarkaFiltre.ValueMember = "Id";
            cbMarkaFiltre.SelectedIndex = -1;
        }

        private void cbKategoriFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            Filtrele();
        }

        private void cbMarkaFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            Filtrele();
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            Filtrele();
        }

        void KolonlariAyarla()
        {
            viewUrunler.PopulateColumns();
            if (viewUrunler.Columns.Count == 0)
                return;

            viewUrunler.Columns["Id"].Caption = "ID";
            viewUrunler.Columns["UrunAdi"].Caption = "Ürün Adı";
            viewUrunler.Columns["Kategori"].Caption = "Kategori";
            viewUrunler.Columns["Marka"].Caption = "Marka";
            viewUrunler.Columns["UrunFiyati"].Caption = "Fiyat";
            viewUrunler.Columns["Kdv"].Caption = "KDV (%)";
            viewUrunler.Columns["StokMiktari"].Caption = "Stok";
            viewUrunler.Columns["Aciklama"].Caption = "Açıklama";
            viewUrunler.Columns["UrunFiyati"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            viewUrunler.Columns["UrunFiyati"].DisplayFormat.FormatString = "c2";
        }

        void Filtrele()
        {
            var tumUrunler = _urunManager.GetAll(u => u.Aktif == true);

            // Kategori filtresi
            if (cbKategoriFiltre.SelectedItem is Kategori seciliKategori)
            {
                int kategoriId = seciliKategori.Id;
                tumUrunler = tumUrunler.Where(u => u.KategoriId == kategoriId).ToList();
            }

            // Marka filtresi
            if (cbMarkaFiltre.SelectedItem is Marka seciliMarka)
            {
                int markaId = seciliMarka.Id;
                tumUrunler = tumUrunler.Where(u => u.MarkaId == markaId).ToList();
            }

            // Arama filtresi
            if (!string.IsNullOrWhiteSpace(txtArama.Text))
            {
                string arama = txtArama.Text.ToLower();
                tumUrunler = tumUrunler.Where(u => 
                    u.UrunAdi.ToLower().Contains(arama) ||
                    (u.Aciklama != null && u.Aciklama.ToLower().Contains(arama))
                ).ToList();
            }

            // Grid'i güncelle
            var urunListesi = tumUrunler.Select(u => new
            {
                u.Id,
                u.UrunAdi,
                Kategori = u.Kategori?.KategoriAdi ?? "Bilinmiyor",
                Marka = u.Marka?.MarkaAdi ?? "Bilinmiyor",
                u.UrunFiyati,
                u.Kdv,
                u.StokMiktari,
                u.Aciklama
            }).ToList();

            gridUrunler.DataSource = urunListesi;
            KolonlariAyarla();
        }

        private void btnFiltreleriTemizle_Click(object sender, EventArgs e)
        {
            cbKategoriFiltre.SelectedIndex = -1;
            cbMarkaFiltre.SelectedIndex = -1;
            txtArama.Text = string.Empty;
            lblAiDurum.Text = string.Empty;
            Filtrele();
        }

        AiServis aiServis = new AiServis();

        private async void btnAiAra_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtArama.Text))
            {
                lblAiDurum.Text = "Önce arama kutusuna bir cümle yazın.";
                return;
            }

            btnAiAra.Enabled = false;
            lblAiDurum.Text = "Aranıyor...";
            try
            {
                var urunler = _urunManager.GetAll(u => u.Aktif == true);
                if (cbKategoriFiltre.SelectedItem is Kategori seciliKategori)
                    urunler = urunler.Where(u => u.KategoriId == seciliKategori.Id).ToList();
                if (cbMarkaFiltre.SelectedItem is Marka seciliMarka)
                    urunler = urunler.Where(u => u.MarkaId == seciliMarka.Id).ToList();

                var liste = new StringBuilder();
                foreach (var urun in urunler)
                {
                    liste.Append(urun.Id).Append(" | ")
                        .Append(urun.UrunAdi).Append(" | ")
                        .Append(urun.Kategori?.KategoriAdi).Append(" | ")
                        .Append(urun.Marka?.MarkaAdi).Append(" | ")
                        .Append(urun.UrunFiyati).Append(" | stok ")
                        .Append(urun.StokMiktari).Append(" | ")
                        .Append(urun.Aciklama).AppendLine();
                }

                string istek =
                    "Aşağıdaki ürün listesinden müşterinin isteğine uyan ürünlerin yalnızca Id değerlerini virgülle ayırarak yaz. " +
                    "Başka açıklama yazma. Uyan ürün yoksa 0 yaz.\r\n" +
                    "İstek: " + txtArama.Text.Trim() + "\r\n" +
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
                gridUrunler.DataSource = bulunan.Select(u => new
                {
                    u.Id,
                    u.UrunAdi,
                    Kategori = u.Kategori?.KategoriAdi ?? "Bilinmiyor",
                    Marka = u.Marka?.MarkaAdi ?? "Bilinmiyor",
                    u.UrunFiyati,
                    u.Kdv,
                    u.StokMiktari,
                    u.Aciklama
                }).ToList();
                KolonlariAyarla();
                lblAiDurum.Text = bulunan.Count + " ürün bulundu.";
            }
            catch (Exception ex)
            {
                lblAiDurum.Text = ex.Message;
            }
            finally
            {
                btnAiAra.Enabled = true;
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void viewUrunler_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle >= 0)
            {
                try
                {
                    int urunId = Convert.ToInt32(viewUrunler.GetFocusedRowCellValue("Id"));
                    var urun = _urunManager.Get(urunId);
                    
                    if (urun != null)
                    {
                        // Detay bilgilerini göster
                        string detay = $"Ürün Adı: {urun.UrunAdi}\n" +
                                      $"Kategori: {urun.Kategori?.KategoriAdi ?? "Bilinmiyor"}\n" +
                                      $"Marka: {urun.Marka?.MarkaAdi ?? "Bilinmiyor"}\n" +
                                      $"Fiyat: {urun.UrunFiyati:C}\n" +
                                      $"KDV: %{urun.Kdv}\n" +
                                      $"Stok: {urun.StokMiktari}\n" +
                                      $"Açıklama: {urun.Aciklama ?? "Açıklama yok"}";

                        MessageBox.Show(detay, "Ürün Detayı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

