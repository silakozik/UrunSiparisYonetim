using Entities;
using System.Drawing;
using System.Windows.Forms;

namespace UrunSiparisYonetim
{
    public class UrunDetayForm : Form
    {
        private readonly PictureBox pbUrunResim;

        public UrunDetayForm(Urun urun)
        {
            Text = "Ürün Detayı";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(420, 430);
            BackColor = Color.White;

            pbUrunResim = new PictureBox
            {
                Location = new Point(120, 16),
                Size = new Size(180, 150),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            Label lblDetay = new Label
            {
                Location = new Point(24, 180),
                Size = new Size(372, 190),
                Text =
                    "Ürün Adı: " + urun.UrunAdi + "\n" +
                    "Kategori: " + (urun.Kategori?.KategoriAdi ?? "Bilinmiyor") + "\n" +
                    "Marka: " + (urun.Marka?.MarkaAdi ?? "Bilinmiyor") + "\n" +
                    "Fiyat: " + urun.UrunFiyati.ToString("C") + "\n" +
                    "KDV: %" + urun.Kdv + "\n" +
                    "Stok: " + urun.StokMiktari + "\n" +
                    "Açıklama: " + (urun.Aciklama ?? "Açıklama yok")
            };

            Button btnTamam = new Button
            {
                Text = "Tamam",
                Location = new Point(310, 385),
                Size = new Size(86, 30),
                DialogResult = DialogResult.OK
            };

            Controls.Add(pbUrunResim);
            Controls.Add(lblDetay);
            Controls.Add(btnTamam);
            AcceptButton = btnTamam;

            UrunGorselYardimcisi.Goster(pbUrunResim, urun.ResimYolu);
            ThemeManager.ApplyBaseTheme(this);
            lblDetay.ForeColor = Color.Black;
            lblDetay.BackColor = Color.White;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && pbUrunResim != null && pbUrunResim.Image != null)
            {
                pbUrunResim.Image.Dispose();
                pbUrunResim.Image = null;
            }
            base.Dispose(disposing);
        }
    }
}
