using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using Entities;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UrunSiparisYonetim
{
    public partial class MarkaYonetimi : Form
    {
        public MarkaYonetimi()
        {
            InitializeComponent();
            ThemeManager.ApplyBaseTheme(this);
            this.Resize += MarkaYonetimi_Resize;
            CenterControls();
        }

        private void MarkaYonetimi_Resize(object sender, EventArgs e)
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

            gridMarkalar.SetBounds(margin, top, gridWidth, gridHeight);
            groupBox1.Left = gridMarkalar.Right + spacing;
            groupBox1.Top = top + Math.Max(0, (gridMarkalar.Height - groupBox1.Height) / 2);
        }
        MarkaManager manager = new MarkaManager();
        void Yukle()
        {
            gridMarkalar.DataSource = manager.GetAll();
            viewMarkalar.PopulateColumns();
            KolonBaslik("Id", "No");
            KolonBaslik("MarkaAdi", "Marka Adı");
            KolonBaslik("Aciklamasi", "Açıklama");
            KolonBaslik("EklenmeTarihi", "Eklenme Tarihi");
            KolonBaslik("Aktif", "Aktif");
        }

        private void MarkaYonetimi_Load(object sender, EventArgs e)
        {
            Yukle();
        }

        void Temizle()
        {
            txtMarkaAciklamasi.Text = string.Empty;
            txtMarkaAdi.Text = string.Empty;
            lblEklenmeTarihi.Text = string.Empty;  
            cbDurum.Checked = false;
            lblId.Text = "0";
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            int islemSonucu = manager.Add(
                new Marka
                {
                    MarkaAdi = txtMarkaAdi.Text,
                    Aciklamasi = txtMarkaAciklamasi.Text,
                    Aktif = cbDurum.Checked,
                    EklenmeTarihi = DateTime.Now,
                }
                );
            if (islemSonucu > 0)
            {
                Temizle();
                Yukle();
                MessageBox.Show("Kayıt Eklendi!");
            }
            else MessageBox.Show("Kayıt Eklenemedi!");
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(lblId.Text);
            if (id > 0)
            {
                int islemSonucu = manager.Update(
                    new Marka
                    {
                        Id = id,
                        MarkaAdi = txtMarkaAdi.Text,
                        Aciklamasi = txtMarkaAciklamasi.Text,
                        Aktif = cbDurum.Checked,
                        EklenmeTarihi = Convert.ToDateTime(lblEklenmeTarihi.Text),
                    }
                    );
                if (islemSonucu > 0)
                {
                    Temizle();
                    Yukle();
                    MessageBox.Show("Kayıt Güncellendi!");
                }
                else MessageBox.Show("Kayıt Güncellenemedi!");
            }
            else MessageBox.Show("Listeden Güncellenecek Kayıt Seçiniz!");
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(lblId.Text);
            if (id > 0)
            {
                if (MessageBox.Show("Kaydı silmek istediğinize emin misiniz?", "Uyarı", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) 
                    == DialogResult.OK)
                {
                    int islemSonucu = manager.Delete(id);
                    if (islemSonucu > 0)
                    {
                        Temizle();
                        Yukle();
                        MessageBox.Show("Kayıt Silindi!");
                    }
                    else MessageBox.Show("Kayıt Silinemedi!");
                }          
            }
            else MessageBox.Show("Listeden Silinecek Kayıt Seçiniz!");
        }
       
        private void viewMarkalar_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            var marka = viewMarkalar.GetFocusedRow() as Marka;
            if (marka == null)
                return;

            lblId.Text = marka.Id.ToString();
            txtMarkaAdi.Text = marka.MarkaAdi;
            txtMarkaAciklamasi.Text = marka.Aciklamasi;
            lblEklenmeTarihi.Text = marka.EklenmeTarihi.ToString();
            cbDurum.Checked = marka.Aktif;
        }

        void KolonBaslik(string alan, string baslik)
        {
            var kolon = viewMarkalar.Columns[alan];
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

        }

        private void ürünYönetimiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UrunYonetimi urunYonetimi = new UrunYonetimi();
            this.Close();   
            urunYonetimi.ShowDialog();  
        }

        private void kullanıcıYönetimiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            KullaniciYonetimi kullaniciYonetimi = new KullaniciYonetimi();
            this.Close();
            kullaniciYonetimi.ShowDialog();
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
