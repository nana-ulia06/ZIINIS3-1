using System.Security.Cryptography;

namespace lab2
{
    public class Entropy
    {
        public double CalculateEntropy(string text)
        {
            text = text.ToLower();
            var frequency = new Dictionary<char, int>();

            foreach (char c in text)
            {
                if (char.IsLetter(c))
                {
                    if (!frequency.ContainsKey(c))
                    {
                        frequency[c] = 0;
                    }
                    frequency[c]++;
                }
            }

            double total = frequency.Values.Sum();
            double entropy = 0;

            foreach (var count in frequency.Values)
            {
                double probab = count / total;
                entropy -= probab * Math.Log2(probab);
            }
            return entropy;
        }
        public double CalculateBinaryEntropy(string filename)
        {
            string bintext = File.ReadAllText(filename).Trim();
            int length = bintext.Length;

            if (length == 0) { return 0; }

            double p1 = bintext.Count(c => c == '1') / (double)length;
            double p0 = 1.0 - p1;

            double entropy = 0;

            if (p0 > 0)
            {
                entropy -= p0 * Math.Log2(p0);
            }
            if (p1 > 0)
            {
                entropy -= p1 * Math.Log2(p1);
            }

            return entropy;
        }
        public double CalculateInfo(double entropy, int length)
        {
            return entropy * length;
        }
        public double EffectiveEntropy(double entropy, double errors)
        {
            return entropy * (1-errors);
        }
        public string ReadFromFile(string filename)
        {
            return File.ReadAllText(filename);
        }
    }
}
