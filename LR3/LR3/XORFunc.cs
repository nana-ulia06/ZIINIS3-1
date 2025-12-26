using System.Text;

namespace LR3
{
    public class XORFunc
    {
        public byte[] XorBuffers(byte[] a, byte[] b)
        {
            int maxLen = Math.Max(a.Length, b.Length);
            byte[] result = new byte[maxLen];

            for (int i=0;i<maxLen;i++)
            {
                byte byteA = (i < a.Length) ? a[i] : (byte)0;
                byte byteB = (i < b.Length) ? b[i] : (byte)0;
                result[i] = (byte)(byteA ^ byteB);
            }

            return result;
        }
        public string XorStrings(string a, string b, Encoding encoding)
        {
            byte[] bytesA = encoding.GetBytes(a);
            byte[] bytesB = encoding.GetBytes(b);
            byte[] result = XorBuffers(bytesA, bytesB);
            return Convert.ToBase64String(result);
        }
    }
}
