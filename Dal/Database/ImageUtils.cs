using System.IO;
// Không using System.Drawing để tránh nhầm lẫn, ta sẽ gọi trực tiếp

namespace DesignWinForm.Database
{
    public class ImageUtils
    {
        // 1. Chuyển ảnh (System.Drawing.Image) thành mảng byte để lưu xuống SQL
        public static byte[] ImageToByteArray(System.Drawing.Image imageIn)
        {
            if (imageIn == null) return null;
            using (var ms = new MemoryStream())
            {
                // Lưu dưới dạng PNG để giữ chất lượng
                imageIn.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        // 2. Chuyển mảng byte từ SQL thành ảnh để hiển thị lên PictureBox
        public static System.Drawing.Image ByteArrayToImage(byte[] byteArrayIn)
        {
            if (byteArrayIn == null || byteArrayIn.Length == 0) return null;
            using (var ms = new MemoryStream(byteArrayIn))
            {
                System.Drawing.Image returnImage = System.Drawing.Image.FromStream(ms);
                return returnImage;
            }
        }
    }
}