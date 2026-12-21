using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UrunSiparisYonetim
{
    public static class UrunGorselYardimcisi
    {
        public static void Goster(PictureBox kutu, string yol)
        {
            if (kutu.Image != null)
            {
                kutu.Image.Dispose();
                kutu.Image = null;
            }

            string tamYol = TamYol(yol);
            if (string.IsNullOrWhiteSpace(tamYol) || !File.Exists(tamYol))
                return;

            using (FileStream stream = new FileStream(tamYol, FileMode.Open, FileAccess.Read))
            using (Image image = Image.FromStream(stream))
            {
                kutu.Image = new Bitmap(image);
            }
        }

        public static string TamYol(string yol)
        {
            if (string.IsNullOrWhiteSpace(yol))
                return null;
            if (Path.IsPathRooted(yol))
                return yol;
            return Path.Combine(Application.StartupPath, yol);
        }
    }
}
