using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace LR10
{
    public class Program
    {
        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Введите размер окна словаря n1 = ");
            int p = int.Parse(Console.ReadLine());

            Console.Write("Введите размер окна буфера n2 = ");
            int q = int.Parse(Console.ReadLine());

            Console.Write("Введите строку для преобразования: ");
            string text = Console.ReadLine();

            Console.WriteLine($"\nРазмер исходного текста: {text.Length} символов");

            Stopwatch sw = new Stopwatch();

            sw.Start();
            var compressed = Compress(text, p, q);
            sw.Stop();
            long compressTime = sw.ElapsedMilliseconds;

            sw.Restart();
            string decompressed = Decompess(compressed);
            sw.Stop();
            long decompressTime = sw.ElapsedMilliseconds;

            Console.WriteLine($"Время сжатия: {compressTime} мс");
            Console.WriteLine($"Время распаковки: {decompressTime} мс");
            Console.WriteLine($"Размер сжатых данных: {compressed.Count * 3} условных единиц");

            double K =
                (double)text.Length / (compressed.Count * 3);

            Console.WriteLine($"Коэффициент сжатия K = {K:F2}");

            //Console.WriteLine($"Корректность восстановления: {text == decompressed}");
        }
        struct Token
        {
            public int Offset;
            public int Length;
            public char NextChar;
            public Token(int offset, int length, char nextchar)
            {
                Offset = offset;
                Length = length;
                NextChar = nextchar;
            }
        };
        static List<Token> Compress(string input, int n1, int n2)
        {
            List<Token> result = new List<Token>();
            int i = 0;

            Console.WriteLine("Процесс сжатия: ");

            while (i < input.Length)
            {
                int maxLength = 0;
                int bestOffset = 0;

                int start = Math.Max(0, i - n1);
                string dictionary = input.Substring(start, i - start);
                dictionary = dictionary.PadLeft(n1, '.');
                string buff = input.Substring(i, Math.Min(n2, input.Length - i));
                buff = buff.PadRight(n2, '.');

                for (int j = start; j < i; j++)
                {
                    int length = 0;

                    while (length < n2 &&
                           i + length < input.Length &&
                           input[j + length] == input[i + length])
                    {
                        length++;
                    }

                    if (length > maxLength)
                    {
                        maxLength = length;
                        bestOffset = i - j;
                    }
                }
                char nextChar = (i + maxLength < input.Length)
                    ? input[i + maxLength]
                    : '\0';

                var token = new Token(bestOffset, maxLength, nextChar);
                result.Add(token);

                Console.WriteLine($"Позиция i = {i}");
                Console.WriteLine($"Словарь p = {dictionary}");
                Console.WriteLine($"Буфер   q = {buff}");
                Console.WriteLine($"Триада {token.Offset}, {token.Length}, {token.NextChar}\n");

                i += maxLength + 1;
            }
            return result;
        }
        static string Decompess(List<Token> tokens)
        {
            StringBuilder output = new StringBuilder();

            Console.WriteLine("Процесс распаковки: ");

            int step = 1;

            foreach (var token in tokens)
            {
                if (token.Offset > 0 && token.Length>0)
                {
                    int start = output.Length - token.Offset;
                    for (int i =0;i<token.Length;i++)
                    {
                        output.Append(output[start + i]);
                    }
                }
                if (token.NextChar != '\0')
                {
                    output.Append(token.NextChar);
                }
                Console.WriteLine($" {step}: {token.Offset}, {token.Length}, {token.NextChar}. {output}");
                step++;
            }
            return output.ToString();
        }
    }
}