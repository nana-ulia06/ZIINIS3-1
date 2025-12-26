using System;
using System.Collections.Generic;
using System.Linq;

namespace CompressionMethods
{
    class Program
    {
        // Вспомогательный класс для узла дерева Хаффмана
        class HuffmanNode : IComparable<HuffmanNode>
        {
            public char Symbol { get; set; }
            public int Frequency { get; set; }
            public HuffmanNode Left { get; set; }
            public HuffmanNode Right { get; set; }

            public int CompareTo(HuffmanNode other)
            {
                return Frequency.CompareTo(other.Frequency);
            }
        }

        // Метод Шеннона – Фано
        static Dictionary<char, string> ShannonFano(Dictionary<char, int> frequencies)
        {
            var sortedSymbols = frequencies.OrderByDescending(x => x.Value)
                                          .Select(x => new KeyValuePair<char, int>(x.Key, x.Value))
                                          .ToList();
            var codes = new Dictionary<char, string>();
            ShannonFanoRecursive(sortedSymbols, 0, sortedSymbols.Count - 1, "", codes);
            return codes;
        }
        static void ShannonFanoRecursive(List<KeyValuePair<char, int>> symbols, int start, int end, string code, Dictionary<char, string> codes)
        {
            if (start >= end)
            {
                codes[symbols[start].Key] = code;
                return;
            }

            int total = 0;
            for (int i = start; i <= end; i++)
                total += symbols[i].Value;

            int half = 0;
            int splitIndex = start;
            for (int i = start; i <= end; i++)
            {
                half += symbols[i].Value;
                if (half * 2 >= total)
                {
                    splitIndex = i;
                    break;
                }
            }

            for (int i = start; i <= splitIndex; i++)
                ShannonFanoRecursive(symbols, start, splitIndex, code + "0", codes);

            for (int i = splitIndex + 1; i <= end; i++)
                ShannonFanoRecursive(symbols, splitIndex + 1, end, code + "1", codes);
        }

        // Метод Хаффмана
        static Dictionary<char, string> Huffman(Dictionary<char, int> frequencies)
        {
            var heap = new SortedSet<HuffmanNode>(Comparer<HuffmanNode>.Create((a, b) =>
                a.Frequency == b.Frequency ? a.GetHashCode().CompareTo(b.GetHashCode()) : a.Frequency.CompareTo(b.Frequency)));

            foreach (var kvp in frequencies)
            {
                heap.Add(new HuffmanNode { Symbol = kvp.Key, Frequency = kvp.Value });
            }

            while (heap.Count > 1)
            {
                var left = heap.Min;
                heap.Remove(left);
                var right = heap.Min;
                heap.Remove(right);

                var parent = new HuffmanNode
                {
                    Frequency = left.Frequency + right.Frequency,
                    Left = left,
                    Right = right
                };
                heap.Add(parent);
            }

            var codes = new Dictionary<char, string>();
            TraverseTree(heap.Min, "", codes);
            return codes;
        }

        static void TraverseTree(HuffmanNode node, string code, Dictionary<char, string> codes)
        {
            if (node.Left == null && node.Right == null)
            {
                codes[node.Symbol] = code;
                return;
            }

            if (node.Left != null)
                TraverseTree(node.Left, code + "0", codes);

            if (node.Right != null)
                TraverseTree(node.Right, code + "1", codes);
        }
        static string Encode(string message, Dictionary<char, string> codes)
        {
            return string.Concat(message.Select(c => codes[c]));
        }
        static string Decode(string encoded, Dictionary<char, string> codes)
        {
            var reverseCodes = codes.ToDictionary(x => x.Value, x => x.Key);
            string result = "";
            string buffer = "";

            foreach (char bit in encoded)
            {
                buffer += bit;
                if (reverseCodes.ContainsKey(buffer))
                {
                    result += reverseCodes[buffer];
                    buffer = "";
                }
            }

            return result;
        }
        static void Main(string[] args)
        {
            string message = "Дужик Ульяна";

            // Подсчёт частот символов
            var frequencies = message.GroupBy(c => c)
                                     .ToDictionary(g => g.Key, g => g.Count());

            Console.WriteLine("Сообщение: " + message);
            Console.WriteLine("\nЧастоты появления символов:");
            foreach (var kvp in frequencies)
            {
                Console.WriteLine($"'{kvp.Key}' : {kvp.Value}");
            }

            // 1. Шеннон – Фано
            var sfCodes = ShannonFano(frequencies);
            string sfEncoded = Encode(message, sfCodes);
            string sfDecoded = Decode(sfEncoded, sfCodes);

            Console.WriteLine("\nМетод Шеннона – Фано:");
            Console.WriteLine("Коды символов:");
            foreach (var kvp in sfCodes.OrderBy(x => x.Value.Length))
            {
                Console.WriteLine($"'{kvp.Key}' : {kvp.Value}");
            }
            Console.WriteLine($"Закодированнное сообещние: {sfEncoded}");
            Console.WriteLine($"Декодированное сообщение: {sfDecoded}");
            Console.WriteLine($"Длина кода (бит): {sfEncoded.Length}");

            // 2. Хаффман
            var huffCodes = Huffman(frequencies);
            string huffEncoded = Encode(message, huffCodes);
            string huffDecoded = Decode(huffEncoded, huffCodes);

            Console.WriteLine("\nМетод Хаффмана:");
            Console.WriteLine("Коды символов:");
            foreach (var kvp in huffCodes.OrderBy(x => x.Value.Length))
            {
                Console.WriteLine($"'{kvp.Key}' : {kvp.Value}");
            }
            Console.WriteLine($"Закодированнное сообещние: {huffEncoded}");
            Console.WriteLine($"Декодированное сообщение: {huffDecoded}");
            Console.WriteLine($"Длина кода (бит): {huffEncoded.Length}");

            // 3. Эффективность сжатия
            int asciiLength = message.Length * 8; // 8 бит на символ в ASCII

            Console.WriteLine("\nЭффективность сжатия:");
            Console.WriteLine($"Длина в ASCII (бит): {asciiLength}");
            Console.WriteLine($"Длина (бит), Шеннон – Фано: {sfEncoded.Length}");
            Console.WriteLine($"Длина (бит), Хаффман: {huffEncoded.Length}");
            Console.WriteLine($"Коэффициент сжатия Шеннон – Фано: {(double)asciiLength / sfEncoded.Length:F2}");
            Console.WriteLine($"Коэффициент сжатия Хаффмана: {(double)asciiLength / huffEncoded.Length:F2}");
        }
    }
}