using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.Security;

namespace MV.WorldObject.AntiCheat
{
    public static class ImageWatermark
    {
        public static byte[] AddToArray(byte[] bytes)
        {
            if (bytes == null || bytes.Length < 1)
            {
                return bytes;
            }
            string text = EncryptedWatermark();
            int[] array = WatermarkPositions("KoGaMa".Length + bytes.Length + 12, text);
            int num = array[0];
            byte[] array2 = new byte[array.Length + "KoGaMa".Length + bytes.Length];
            int num2 = 0;
            for (int i = 0; i < "KoGaMa".Length; i++)
            {
                array2[num2++] = (byte)"KoGaMa"[i];
            }
            int num3 = 0;
            for (int j = 0; j < bytes.Length; j++)
            {
                if (j == num && num3 < array.Length)
                {
                    array2[num2++] = (byte)text[num3];
                    if (num3 < array.Length - 1)
                    {
                        num3++;
                        num = array[num3];
                    }
                }
                array2[num2++] = bytes[j];
            }
            return array2;
        }

        private static int[] WatermarkPositions(int max, string encrypt)
        {
            int[] array = new int[encrypt.Length];
            Random random = new Random(470990);
            for (int i = 0; i < encrypt.Length; i++)
            {
                array[i] = random.Next("KoGaMa".Length, max);
            }
            Array.Sort(array);
            return array;
        }

        private static string EncryptedWatermark()
        {
            string text = SecurityHelper.Encrypt(DateTime.UtcNow.ToString("yy-MM-dd") + "-no-shit-sherlock");
            if (text.Length > 12)
            {
                text = text.Substring(0, 12);
            }
            return text;
        }
    }
}
