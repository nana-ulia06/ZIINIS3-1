namespace LR3
{
    public class Entropy
    {
        public double CalculateEntropyS(string text)
        {
            text = text.ToLower();
            var frequency = new Dictionary<char, int>();

            foreach (char c in text)
            {
                if (char.IsLetterOrDigit(c))
                {
                    if (!frequency.ContainsKey(c))
                    {
                        frequency[c] = 0;
                    }
                    frequency[c]++;
                }
            }

            double total = frequency.Values.Sum();
            double entropyS = 0;

            foreach (var count in frequency.Values)
            {
                double probab = count / total;
                entropyS -= probab * Math.Log2(probab);
            }
            return entropyS;
        }
        public double CalculateEntropyH(string text)
        {
            text = text.ToLower();
            var frequency = new Dictionary<char, int>();

            foreach (char c in text)
            {
                if (char.IsLetterOrDigit(c))
                {
                    if (!frequency.ContainsKey(c))
                    {
                        frequency[c] = 0;
                    }
                    frequency[c]++;
                }
            }

            int absSize = frequency.Count;

            double entropyH = 0;
            entropyH = Math.Log2(absSize);

            return entropyH;
        }
        public double CalculateRedundancy(double entS, double entH)
        {
            if (entH == 0) return 0;
            return (entH - entS) / entH;
        }
    }
}
