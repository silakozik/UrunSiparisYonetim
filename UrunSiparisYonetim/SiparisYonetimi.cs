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
    public partial class SiparisYonetimi : Form
    {
        public SiparisYonetimi()
        {
            InitializeComponent();
            ThemeManager.ApplyBaseTheme(this);
            this.Resize += SiparisYonetimi_Resize;
            CenterControls();
        }

        private void SiparisYonetimi_Resize(object sender, EventArgs e)
        {
            CenterControls();
        }

        private void CenterControls()
        {
            int margin = 12;
            int spacing = 16;
            int top = 12;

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
                ClientSize = new Size(
                    Math.Max(ClientSize.Width, neededWidth),
                    Math.Max(ClientSize.Height, neededHeight));
            }

            int gridWidth = ClientSize.Width - margin - spacing - groupBox1.Width - margin;
            if (gridWidth < 420)
                gridWidth = 420;
            int gridHeight = ClientSize.Height - top - margin;
            if (gridHeight < groupBox1.Height)
                gridHeight = groupBox1.Height;

            gridSiparisler.SetBounds(margin, top, gridWidth, gridHeight);
            groupBox1.Left = gridSiparisler.Right + spacing;
            groupBox1.Top = top + Math.Max(0, (gridSiparisler.Height - groupBox1.Height) / 2);
        }

        SiparisManager manager = new SiparisManager();  
        MusteriManager musteri = new MusteriManager();  
        UrunManager urun = new UrunManager();  

        void Yukle()
        {
            var siparisler = manager.GetAll().OrderByDescending(s => s.SiparisTarihi).ToList();
            gridSiparisler.DataSource = siparisler;
            viewSiparisler.PopulateColumns();
            KolonGizle("Urun");
            KolonGizle("Musteri");
            KolonBaslik("Id", "No");
            KolonBaslik("SiparisNo", "Sipariş No");
            KolonBaslik("MusteriId", "Müşteri No");
            KolonBaslik("UrunId", "Ürün No");
            KolonBaslik("Miktar", "Miktar");
            KolonBaslik("ToplamTutar", "Toplam Tutar");
            KolonBaslik("Durum", "Durum");
            KolonBaslik("SiparisTarihi", "Sipariş Tarihi");
            var tutarKolonu = viewSiparisler.Columns["ToplamTutar"];
            if (tutarKolonu != null)
            {
                tutarKolonu.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                tutarKolonu.DisplayFormat.FormatString = "c2";
            }
            var tarihKolonu = viewSiparisler.Columns["SiparisTarihi"];
            if (tarihKolonu != null)
            {
                tarihKolonu.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
                tarihKolonu.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            }

            cbMusteriler.DataSource = musteri.GetAll();
            cbMusteriler.DisplayMember = "Adi";
            cbMusteriler.ValueMember = "Id";

            cbUrunler.DataSource = urun.GetAll(u => u.Aktif == true);
            cbUrunler.DisplayMember = "UrunAdi";
            cbUrunler.ValueMember = "Id";
        }

        void Temizle()
        {
            txtSiparisNo.Text = string.Empty;
            txtMiktar.Text = string.Empty;
            txtToplamTutar.Text = string.Empty;
            cbDurum.SelectedIndex = -1;
            cbUrunler.SelectedIndex = -1;
            cbMusteriler.SelectedIndex = -1;
            lblId.Text = "0";
        }

        private void SiparisYonetimi_Load(object sender, EventArgs e)
        {
            Yukle();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSiparisNo.Text))
                {
                    MessageBox.Show("Sipariş No boş geçilemez!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cbMusteriler.SelectedValue == null || cbUrunler.SelectedValue == null)
                {
                    MessageBox.Show("Müşteri ve Ürün seçilmelidir!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int miktar = string.IsNullOrWhiteSpace(txtMiktar.Text) ? 1 : int.Parse(txtMiktar.Text);
                if (miktar <= 0)
                {
                    MessageBox.Show("Miktar 0'dan büyük olmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int urunId = Convert.ToInt32(cbUrunler.SelectedValue);
                var secilenUrun = urun.Get(urunId);
                
                if (miktar > secilenUrun.StokMiktari)
                {
                    MessageBox.Show("Yeterli stok bulunmamaktadır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Toplam tutar hesaplama
                decimal toplamTutar = 0;
                if (!string.IsNullOrWhiteSpace(txtToplamTutar.Text))
                {
                    toplamTutar = decimal.Parse(txtToplamTutar.Text);
                }
                else
                {
                    // Otomatik hesapla
                    decimal birimFiyat = secilenUrun.UrunFiyati;
                    decimal araToplam = birimFiyat * miktar;
                    decimal kdvTutari = araToplam * secilenUrun.Kdv / 100;
                    toplamTutar = araToplam + kdvTutari;
                }

                string durum = cbDurum.SelectedItem != null ? cbDurum.SelectedItem.ToString() : "Bekliyor";

                var sonuc = manager.Add(
                    new Siparis
                    {
                        MusteriId = Convert.ToInt32(cbMusteriler.SelectedValue),
                        SiparisNo = txtSiparisNo.Text,
                        SiparisTarihi = dtpSiparisTarihi.Value,
                        UrunId = urunId,
                        Miktar = miktar,
                        ToplamTutar = toplamTutar,
                        Durum = durum
                    }
                    );
                if (sonuc > 0)
                {
                    // Stok güncelleme
                    secilenUrun.StokMiktari -= miktar;
                    urun.Update(secilenUrun);

                    Yukle();       
                    Temizle();
                    MessageBox.Show("Kayıt Eklendi!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata Oluştu! Kayıt Eklenemedi!\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (lblId.Text == "0")
                {
                    MessageBox.Show("Listeden Güncellenecek Kaydı Seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtSiparisNo.Text))
                {
                    MessageBox.Show("Sipariş No boş geçilemez!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cbMusteriler.SelectedValue == null || cbUrunler.SelectedValue == null)
                {
                    MessageBox.Show("Müşteri ve Ürün seçilmelidir!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int siparisId = Convert.ToInt32(lblId.Text);
                var eskiSiparis = manager.Get(siparisId);
                
                int miktar = string.IsNullOrWhiteSpace(txtMiktar.Text) ? 1 : int.Parse(txtMiktar.Text);
                if (miktar <= 0)
                {
                    MessageBox.Show("Miktar 0'dan büyük olmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int urunId = Convert.ToInt32(cbUrunler.SelectedValue);
                var secilenUrun = urun.Get(urunId);

                // Stok kontrolü (eski siparişin miktarını geri ekle, yeni miktarı çıkar)
                int miktarFarki = miktar - eskiSiparis.Miktar;
                if (miktarFarki > secilenUrun.StokMiktari)
                {
                    MessageBox.Show("Yeterli stok bulunmamaktadır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Toplam tutar hesaplama
                decimal toplamTutar = 0;
                if (!string.IsNullOrWhiteSpace(txtToplamTutar.Text))
                {
                    toplamTutar = decimal.Parse(txtToplamTutar.Text);
                }
                else
                {
                    // Otomatik hesapla
                    decimal birimFiyat = secilenUrun.UrunFiyati;
                    decimal araToplam = birimFiyat * miktar;
                    decimal kdvTutari = araToplam * secilenUrun.Kdv / 100;
                    toplamTutar = araToplam + kdvTutari;
                }

                string durum = cbDurum.SelectedItem != null ? cbDurum.SelectedItem.ToString() : eskiSiparis.Durum;

                var sonuc = manager.Update(
                   new Siparis
                   {
                       Id = siparisId,
                       MusteriId = Convert.ToInt32(cbMusteriler.SelectedValue),
                       SiparisNo = txtSiparisNo.Text,
                       SiparisTarihi = dtpSiparisTarihi.Value,
                       UrunId = urunId,
                       Miktar = miktar,
                       ToplamTutar = toplamTutar,
                       Durum = durum
                   }
                   );
                if (sonuc > 0)
                {
                    // Stok güncelleme
                    secilenUrun.StokMiktari -= miktarFarki;
                    urun.Update(secilenUrun);

                    Yukle();
                    Temizle();
                    MessageBox.Show("Kayıt Güncellendi!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata Oluştu! Kayıt Güncellenemedi!\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (lblId.Text == "0")
                {
                    MessageBox.Show("Listden Silinecek Kaydı Seçiniz!");
                }
                else
                {
                    var sonuc = manager.Delete(Convert.ToInt32(lblId.Text));
                    if (sonuc > 0)
                    {
                        Yukle();
                        Temizle();
                        MessageBox.Show("Kayıt Silindi!");
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Hata Oluştu! Kayıt Silinemedi!");
            }
        }

        private void viewSiparisler_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            try
            {
                var satir = viewSiparisler.GetFocusedRow() as Siparis;
                if (satir == null)
                    return;

                var siparis = manager.Get(satir.Id);
                txtSiparisNo.Text = siparis.SiparisNo;
                cbMusteriler.SelectedValue = siparis.MusteriId;
                cbUrunler.SelectedValue = siparis.UrunId;
                dtpSiparisTarihi.Value = siparis.SiparisTarihi;
                txtMiktar.Text = siparis.Miktar.ToString();
                txtToplamTutar.Text = siparis.ToplamTutar.ToString();
                
                // Durum combobox'ını doldur
                if (cbDurum.Items.Count == 0)
                {
                    cbDurum.Items.AddRange(new string[] { "Bekliyor", "Onaylandı", "İptal", "TeslimEdildi" });
                }
                
                if (!string.IsNullOrEmpty(siparis.Durum))
                {
                    int index = cbDurum.Items.IndexOf(siparis.Durum);
                    if (index >= 0)
                        cbDurum.SelectedIndex = index;
                }
                
                lblId.Text = siparis.Id.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata Oluştu! Kayıt Getirilemedi!\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void KolonGizle(string alan)
        {
            var kolon = viewSiparisler.Columns[alan];
            if (kolon != null)
                kolon.Visible = false;
        }

        void KolonBaslik(string alan, string baslik)
        {
            var kolon = viewSiparisler.Columns[alan];
            if (kolon != null)
                kolon.Caption = baslik;
        }

        private void cbUrunler_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Ürün seçildiğinde otomatik fiyat hesaplama
            if (cbUrunler.SelectedValue != null && !string.IsNullOrWhiteSpace(txtMiktar.Text))
            {
                try
                {
                    int urunId = Convert.ToInt32(cbUrunler.SelectedValue);
                    var secilenUrun = urun.Get(urunId);
                    int miktar = int.Parse(txtMiktar.Text);
                    
                    if (miktar > 0 && secilenUrun != null)
                    {
                        decimal birimFiyat = secilenUrun.UrunFiyati;
                        decimal araToplam = birimFiyat * miktar;
                        decimal kdvTutari = araToplam * secilenUrun.Kdv / 100;
                        decimal toplamTutar = araToplam + kdvTutari;
                        
                        txtToplamTutar.Text = toplamTutar.ToString("F2");
                    }
                }
                catch { }
            }
        }

        private void txtMiktar_TextChanged(object sender, EventArgs e)
        {
            // Miktar değiştiğinde otomatik fiyat hesaplama
            if (cbUrunler.SelectedValue != null && !string.IsNullOrWhiteSpace(txtMiktar.Text))
            {
                try
                {
                    int urunId = Convert.ToInt32(cbUrunler.SelectedValue);
                    var secilenUrun = urun.Get(urunId);
                    int miktar = int.Parse(txtMiktar.Text);
                    
                    if (miktar > 0 && secilenUrun != null)
                    {
                        decimal birimFiyat = secilenUrun.UrunFiyati;
                        decimal araToplam = birimFiyat * miktar;
                        decimal kdvTutari = araToplam * secilenUrun.Kdv / 100;
                        decimal toplamTutar = araToplam + kdvTutari;
                        
                        txtToplamTutar.Text = toplamTutar.ToString("F2");
                    }
                }
                catch { }
            }
        }
    }
}
