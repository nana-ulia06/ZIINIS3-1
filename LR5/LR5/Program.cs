using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace IterativeCoding
{
    class Program
    {
        static void Main(string[] args)
        {
            var encoder = new IterativeEncoder4x8();

            string infoWord = "01111010011100110110111100001100";
            Console.WriteLine($"Информационное слово (32 бита): {infoWord}");

            var matrix = encoder.EncodeToMatrix(infoWord);
            var (horizontal, vertical) = encoder.CalculateParityBits(matrix);
            var (codeWord, totalBits) = encoder.GenerateCodeWord(infoWord);

            Console.WriteLine("\nМатрица 4x8:");
            encoder.PrintMatrix(infoWord);

            Console.WriteLine($"\nКодовое слово ({totalBits} бит): {codeWord}");

            //Генерируем ошибки
            foreach (int errorCount in new[] { 0, 1, 2 })
            {
                Console.WriteLine($"\nТест с {errorCount} ошибками");

                // Вносим ошибки
                var (erroneousWord, errorPositions) = encoder.IntroduceErrors(codeWord, errorCount);
                Console.WriteLine($"Слово с ошибками:   {erroneousWord}");
                if (errorPositions.Count > 0)
                    Console.WriteLine($"Позиции ошибок: {string.Join(", ", errorPositions)}");
                else
                    Console.WriteLine("Ошибок не внесено.");

                // Попытка исправления
                var (correctedWord, detectedErrors, success) = encoder.FindErrorPositions(erroneousWord);

                Console.WriteLine($"Исправленное слово: {correctedWord}");
                Console.WriteLine($"Обнаружено ошибок: {detectedErrors.Count}");
            }

            encoder.AnalyzeCorrectionCapability();
        }
    }
    public class IterativeEncoder4x8
    {
        private const int ROWS = 4;
        private const int COLS = 8;
        private const int INFO_BITS = 32;

        //Вписывание в матрицу 4x8
        public int[,] EncodeToMatrix(string binaryWord)
        {
            if (binaryWord.Length != INFO_BITS)
                throw new ArgumentException($"Нужно {INFO_BITS} бит, получено {binaryWord.Length}.");

            int[,] matrix = new int[ROWS, COLS];
            int index = 0;

            for (int r = 0; r < ROWS; r++)
                for (int c = 0; c < COLS; c++)
                    matrix[r, c] = binaryWord[index++] - '0';

            return matrix;
        }

        //Вычисление паритетов (по строкам и столбцам)
        public (List<int> horizontal, List<int> vertical) CalculateParityBits(int[,] matrix)
        {
            var horizontal = new List<int>();
            var vertical = new List<int>();

            for (int r = 0; r < ROWS; r++)
                horizontal.Add(Enumerable.Range(0, COLS).Select(c => matrix[r, c]).Aggregate(0, (a, b) => a ^ b));

            for (int c = 0; c < COLS; c++)
                vertical.Add(Enumerable.Range(0, ROWS).Select(r => matrix[r, c]).Aggregate(0, (a, b) => a ^ b));

            return (horizontal, vertical);
        }
        public (string codeWord, int totalBits) GenerateCodeWord(string infoWord)
        {
            var matrix = EncodeToMatrix(infoWord);
            var (horizontal, vertical) = CalculateParityBits(matrix);

            string codeWord = infoWord + string.Join("", horizontal) + string.Join("", vertical);
            return (codeWord, codeWord.Length);
        }

        //Внесение ошибок
        public (string erroneousWord, List<int> errorPositions) IntroduceErrors(string codeWord, int errorCount)
        {
            var rnd = new Random();
            char[] bits = codeWord.ToCharArray();
            var errorPositions = new List<int>();

            var pos = Enumerable.Range(0, INFO_BITS).OrderBy(x => rnd.Next()).Take(errorCount);
            foreach (int i in pos)
            {
                bits[i] = bits[i] == '0' ? '1' : '0';
                errorPositions.Add(i);
            }

            return (new string(bits), errorPositions);
        }

        //Исправление ошибок
        public (string correctedWord, List<int> detectedErrors, bool success) FindErrorPositions(string receivedWord)
        {
            var detectedErrors = new List<int>();

            // Разделяем принятое слово на информационные и проверочные биты
            string receivedInfo = receivedWord.Substring(0, INFO_BITS);
            string receivedParity = receivedWord.Substring(INFO_BITS);

            // Создаем матрицу из принятых информационных битов
            var receivedMatrix = EncodeToMatrix(receivedInfo);

            // Вычисляем проверочные биты для принятой информации
            var (calcHorizontal, calcVertical) = CalculateParityBits(receivedMatrix);

            // Сравниваем вычисленные проверочные биты с принятыми
            var rowMismatch = new List<int>();
            var colMismatch = new List<int>();

            for (int i = 0; i < ROWS; i++)
            {
                if (calcHorizontal[i] != (receivedParity[i] - '0'))
                {
                    rowMismatch.Add(i);
                }
            }

            for (int i = 0; i < COLS; i++)
            {
                if (calcVertical[i] != (receivedParity[ROWS + i] - '0'))
                {
                    colMismatch.Add(i);
                }
            }

            char[] corrected = receivedWord.ToCharArray();
            bool success = false;

            if (rowMismatch.Count == 0 && colMismatch.Count == 0) { success = true; }

            else if (rowMismatch.Count == 1 && colMismatch.Count == 1)
            {
                int errorPos = rowMismatch[0] * COLS + colMismatch[0];
                if (errorPos < INFO_BITS)
                {
                    detectedErrors.Add(errorPos);
                    corrected[errorPos] = corrected[errorPos] == '0' ? '1' : '0';
                    success = true;

                    // Проверяем, исправилась ли ошибка
                    string correctedInfo = new string(corrected, 0, INFO_BITS);
                    var correctedMatrix = EncodeToMatrix(correctedInfo);
                    var (checkHorizontal, checkVertical) = CalculateParityBits(correctedMatrix);

                    // Убеждаемся, что синдром стал нулевым
                    bool horizontalFixed = checkHorizontal.SequenceEqual(calcHorizontal);
                    bool verticalFixed = checkVertical.SequenceEqual(calcVertical);
                    success = horizontalFixed && verticalFixed;
                }
            }
            foreach (var row in rowMismatch)
            {
                foreach (var col in colMismatch)
                {
                    int errorPos = row * COLS + col;
                    if (errorPos < INFO_BITS && !detectedErrors.Contains(errorPos))
                    {
                        detectedErrors.Add(errorPos);
                    }
                }
            }

            return (new string(corrected), detectedErrors, success);
        }
        public void AnalyzeCorrectionCapability()
        {
            int totalTests = 0;
            int totalDetected = 0;
            int totalCorrected = 0;

            for (int errorCount = 0; errorCount <= 2; errorCount++)
            {
                for (int i = 0; i < 20; i++)
                {
                    totalTests++;
                    string info = GenerateRandomWord();
                    var (code, _) = GenerateCodeWord(info);
                    var (errWord, realErrors) = IntroduceErrors(code, errorCount);
                    var (correctedWord, detectedErrors, success) = FindErrorPositions(errWord);

                    if (detectedErrors.Count >= realErrors.Count) totalDetected++;
                    if (correctedWord == code) totalCorrected++;
                }
            }

            Console.WriteLine($"\nАнализ корректирующей способности:");
            Console.WriteLine($"k1 - общее число тестов, k2 - общее число обнаруженных ошибок, k3 - общее число исправленных ошибок");
            Console.WriteLine($"Эффективность обнаружения (k2/k1): {(double)totalDetected / totalTests:P}");
            Console.WriteLine($"Эффективность исправления (k3/k1): {(double)totalCorrected / totalTests:P}");
        }
        public void PrintMatrix(string word)
        {
            for (int i = 0; i < INFO_BITS; i++)
            {
                Console.Write(word[i] + " ");
                if ((i + 1) % COLS == 0) Console.WriteLine();
            }
        }
        private string GenerateRandomWord()
        {
            var rnd = new Random();
            return new string(Enumerable.Range(0, INFO_BITS).Select(_ => rnd.Next(2) == 0 ? '0' : '1').ToArray());
        }
    }
}
