using System;
using System.Text;
using System.Security.Cryptography;

namespace DesignWinForm.Database
{
    public class HashUtils
    {
        public static string ComputeSha256Hash(string rawData)
        {
            // Tạo đối tượng SHA256
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // ComputeHash - trả về mảng byte
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                // Chuyển mảng byte thành chuỗi hex (thập lục phân)
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}