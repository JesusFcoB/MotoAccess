using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Logica.Library
{
    public class UploadImage
    {
        private OpenFileDialog fd = new OpenFileDialog();

        public void cargarImagen(PictureBox pbxInfo)
        {
            pbxInfo.WaitOnLoad = true;
            fd.Filter = "Imagenes| *.jpeg;*.jpg;*.gif;*.png;*.bmp";
            fd.ShowDialog();

            if (fd.FileName != string.Empty)
            {
                pbxInfo.ImageLocation = fd.FileName;
            }

        }

        public byte[] ImageToByte(Image img)
        {
            ImageConverter converter = new ImageConverter();
            return (byte[])converter.ConvertTo(img, typeof(byte[]));
        }
    }
}
