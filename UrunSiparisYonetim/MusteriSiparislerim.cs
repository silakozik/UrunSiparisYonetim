using BL;
using Entities;
using System;
using System.Linq;
using System.Windows.Forms;

namespace UrunSiparisYonetim
{
    public partial class MusteriSiparislerim : Form
    {
        private Musteri _musteri;
        private SiparisManager _siparisManager;
        private UrunManager _urunManager;

        public MusteriSiparislerim(Musteri musteri)
        {
            InitializeComponent();
            _musteri = musteri;
            _siparisManager = new SiparisManager();
            _urunManager = new UrunManager();
            
            ThemeManager.ApplyBaseTheme(this);
            this.Resize += MusteriSiparislerim_Resize;
            CenterControls();
            
            Yukle();
        }

        private void MusteriSiparislerim_Resize(object sender, EventArgs e)
        {
            CenterControls();
        }

        private void CenterControls()
        {
            int spacing = 15;
            // Toplam yükseklik
            int totalHeight = gridSiparisler.Height + spacing + lblToplamSiparis.Height + 5; 
            // Label'lar ve button aynı hizada yaklaşık olarak
            int startY = (this.ClientSize.Height - totalHeight) / 2;
            if (startY < 10) startY = 10;

            // X ortalama
            int startX_Grid = (this.ClientSize.Width - gridSiparisler.Width) / 2;
            
            // Konumlandırma
            gridSiparisler.Location = new System.Drawing.Point(startX_Grid, startY);
            
            // Altbilgiler
            int bottomY = gridSiparisler.Bottom + spacing;
            lblToplamSiparis.Location = new System.Drawing.Point(startX_Grid, bottomY + 10);
            lblToplamTutar.Location = new System.Drawing.Point(lblToplamSiparis.Right + 20, bottomY + 10);
            
            btnKapat.Location = new System.Drawing.Point(gridSiparisler.Right - btnKapat.Width, bottomY);
        }

        void Yukle()
        {
            // Müşterinin siparişlerini getir
            var siparisler = _siparisManager.GetAll(s => s.MusteriId == _musteri.Id)
                .OrderByDescending(s => s.SiparisTarihi)
                .ToList();

            // Grid için özel bir liste oluştur
            var siparisListesi = siparisler.Select(s => new
            {
                s.Id,
                s.SiparisNo,
                UrunAdi = s.Urun?.UrunAdi ?? "Bilinmiyor",
                s.Miktar,
                s.ToplamTutar,
                s.Durum,
                s.SiparisTarihi
            }).ToList();

            gridSiparisler.DataSource = siparisListesi;
            viewSiparisler.PopulateColumns();

            if (viewSiparisler.Columns.Count > 0)
            {
                viewSiparisler.Columns["Id"].Caption = "ID";
                viewSiparisler.Columns["SiparisNo"].Caption = "Sipariş No";
                viewSiparisler.Columns["UrunAdi"].Caption = "Ürün";
                viewSiparisler.Columns["Miktar"].Caption = "Miktar";
                viewSiparisler.Columns["ToplamTutar"].Caption = "Toplam Tutar";
                viewSiparisler.Columns["Durum"].Caption = "Durum";
                viewSiparisler.Columns["SiparisTarihi"].Caption = "Sipariş Tarihi";
                viewSiparisler.Columns["ToplamTutar"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                viewSiparisler.Columns["ToplamTutar"].DisplayFormat.FormatString = "c2";
                viewSiparisler.Columns["SiparisTarihi"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
                viewSiparisler.Columns["SiparisTarihi"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            }

            // Toplam sipariş sayısı ve toplam tutar
            int toplamSiparis = siparisler.Count;
            decimal toplamTutar = siparisler.Sum(s => s.ToplamTutar);
            lblToplamSiparis.Text = $"Toplam Sipariş: {toplamSiparis}";
            lblToplamTutar.Text = $"Toplam Tutar: {toplamTutar:C}";
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void viewSiparisler_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle >= 0)
            {
                try
                {
                    int siparisId = Convert.ToInt32(viewSiparisler.GetFocusedRowCellValue("Id"));
                    var siparis = _siparisManager.Get(siparisId);
                    
                    if (siparis != null)
                    {
                        var urun = _urunManager.Get(siparis.UrunId);
                        
                        // Detay bilgilerini göster
                        string detay = $"Sipariş No: {siparis.SiparisNo}\n" +
                                      $"Ürün: {urun?.UrunAdi ?? "Bilinmiyor"}\n" +
                                      $"Miktar: {siparis.Miktar}\n" +
                                      $"Birim Fiyat: {urun?.UrunFiyati:C ?? 0:C}\n" +
                                      $"KDV: %{urun?.Kdv ?? 0}\n" +
                                      $"Toplam Tutar: {siparis.ToplamTutar:C}\n" +
                                      $"Durum: {siparis.Durum}\n" +
                                      $"Sipariş Tarihi: {siparis.SiparisTarihi:dd.MM.yyyy HH:mm}";

                        MessageBox.Show(detay, "Sipariş Detayı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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


