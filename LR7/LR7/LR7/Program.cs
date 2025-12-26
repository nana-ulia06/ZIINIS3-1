using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LR7_Interleaver
{
    public class Program
    {
        private const int COLS = 6;
        private const int K = 6;
        private const int R = 4;
        private const int N = 10;

        private const string MESSAGE_BITS = "101001010000010011001001011110101000000101010101001001010000101111010010100000100110010010111101010000001010101010010010";
        public static void Main(string[] args)
        {
            Console.WriteLine($"Исходное сообщение ({MESSAGE_BITS.Length} бит):");
            Console.WriteLine(MESSAGE_BITS + "\n");

            // Преобразование строки в массив bool
            bool[] originalBits = StringToBits(MESSAGE_BITS);

            // Разбиваем на группы по K бит
            string[] groups = SplitIntoGroups(MESSAGE_BITS, K);
            Console.WriteLine($"Разбиваем сообщение на {groups.Length} групп по {K} бит:");
            for (int i = 0; i < groups.Length; i++)
            {
                Console.WriteLine(groups[i]);
            }
            Console.WriteLine();

            // Построение проверочной матрицы H
            int[,] H = BuildHMatrix(R, K, N);
            Console.WriteLine($"Проверочная матрица H ({H.GetLength(1)}x{H.GetLength(0)}):");
            PrintMatrix(H);
            Console.WriteLine();

            // Кодирование Хемминга
            bool[] encodedBits = HammingEncode(originalBits, K, R, N);
            Console.WriteLine($"После кодирования Хемминга: {encodedBits.Length} бит\n");

            // Вывод примера кодового слова до перемежения
            Console.WriteLine("Kодовое слово до перемежения");
            Console.WriteLine("Первое кодовое слово (9 бит):");
            PrintCodeWordExample(encodedBits, 0);
            Console.WriteLine();

            // Блочное перемежение
            bool[] interleavedBits = BlockInterleave(encodedBits, COLS);
            Console.WriteLine($"После перемежения: {interleavedBits.Length} бит");

            // Вывод матрицы перемежения
            int rows = (int)Math.Ceiling((double)encodedBits.Length / COLS);
            Console.WriteLine($"Матрица ({rows}x{COLS}):\n");
            PrintInterleavingMatrix(encodedBits, interleavedBits, COLS);

            // Выводим строку после перемежения
            Console.WriteLine("\nСтрока после перемежения:");
            Console.WriteLine(BitsToString(interleavedBits, 0, interleavedBits.Length));

            // Проведение экспериментов с пакетами ошибок в нужном формате
            TestErrorPacketsNewFormat(originalBits, encodedBits, interleavedBits, COLS, K, R, N);

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        // Преобразование строки битов в массив bool
        public static bool[] StringToBits(string bitString)
        {
            bool[] bits = new bool[bitString.Length];
            for (int i = 0; i < bitString.Length; i++)
            {
                bits[i] = bitString[i] == '1';
            }
            return bits;
        }

        // Разбиение на группы по K бит
        public static string[] SplitIntoGroups(string bitString, int groupSize)
        {
            int groupCount = (int)Math.Ceiling((double)bitString.Length / groupSize);
            string[] groups = new string[groupCount];

            for (int i = 0; i < groupCount; i++)
            {
                int start = i * groupSize;
                int length = Math.Min(groupSize, bitString.Length - start);
                groups[i] = bitString.Substring(start, length);

                // Дополняем последнюю группу нулями если нужно
                if (groups[i].Length < groupSize)
                {
                    groups[i] = groups[i].PadRight(groupSize, '0');
                }
            }

            return groups;
        }

        // Вывод примера кодового слова (упрощенная версия)
        public static void PrintCodeWordExample(bool[] bits, int wordIndex)
        {
            int start = wordIndex * N;
            int end = Math.Min(start + N, bits.Length);

            Console.Write("Биты: ");
            for (int i = start; i < end; i++)
            {
                Console.Write(bits[i] ? '1' : '0');
            }

            // Разделяем информационные и проверочные биты
            Console.Write($"\nk = ");
            for (int i = start; i < start + K; i++)
            {
                Console.Write(bits[i] ? '1' : '0');
            }

            Console.Write($"\nr = ");
            for (int i = start + K; i < end; i++)
            {
                Console.Write(bits[i] ? '1' : '0');
            }
            Console.WriteLine();
        }

        // Вывод матрицы перемежения
        public static void PrintInterleavingMatrix(bool[] inputBits, bool[] outputBits, int cols)
        {
            int totalBits = inputBits.Length;
            int rows = (int)Math.Ceiling((double)totalBits / cols);

            // Показываем заполнение матрицы до перемежения
            Console.WriteLine("До перемежения:");
            int bitIndex = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (bitIndex < totalBits)
                        Console.Write(inputBits[bitIndex++] ? '1' : '0');
                    else
                        Console.Write('-');
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // Показываем чтение по столбцам после перемежения
            Console.WriteLine("После перемежения:");
            bitIndex = 0;
            int[,] outputMatrix = new int[rows, cols];

            // Заполняем матрицу вывода для красивого отображения
            for (int j = 0; j < cols; j++)
            {
                for (int i = 0; i < rows; i++)
                {
                    if (bitIndex < outputBits.Length)
                        outputMatrix[i, j] = outputBits[bitIndex++] ? 1 : 0;
                    else
                        outputMatrix[i, j] = -1; // маркер пустой ячейки
                }
            }

            // Выводим матрицу по строкам (уже переставленную)
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (outputMatrix[i, j] >= 0)
                        Console.Write(outputMatrix[i, j]);
                    else
                        Console.Write('-');
                }
                Console.WriteLine();
            }
        }
        // Вывод матрицы H
        public static void PrintMatrix(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(matrix[i, j]);
                }
                Console.WriteLine();
            }
        }
        public static bool[] BlockInterleave(bool[] inputBits, int cols)
        {
            int totalBits = inputBits.Length;
            int rows = (int)Math.Ceiling((double)totalBits / cols);
            int paddedTotal = rows * cols;

            bool[,] matrix = new bool[rows, cols];

            // Запись по строкам
            int bitIndex = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (bitIndex < totalBits)
                        matrix[i, j] = inputBits[bitIndex++];
                    else
                        matrix[i, j] = false;
                }
            }

            // Чтение по столбцам
            bool[] output = new bool[paddedTotal];
            bitIndex = 0;
            for (int j = 0; j < cols; j++)
            {
                for (int i = 0; i < rows; i++)
                {
                    output[bitIndex++] = matrix[i, j];
                }
            }

            return output;
        }
        public static bool[] BlockDeinterleave(bool[] inputBits, int cols)
        {
            int totalBits = inputBits.Length;
            int rows = totalBits / cols;

            bool[,] matrix = new bool[rows, cols];

            // Запись по столбцам
            int bitIndex = 0;
            for (int j = 0; j < cols; j++)
            {
                for (int i = 0; i < rows; i++)
                {
                    matrix[i, j] = inputBits[bitIndex++];
                }
            }

            // Чтение по строкам
            bool[] output = new bool[totalBits];
            bitIndex = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    output[bitIndex++] = matrix[i, j];
                }
            }

            return output;
        }
        public static bool[] HammingEncode(bool[] inputBits, int k, int r, int n)
        {
            int inputLength = inputBits.Length;
            if (inputLength % k != 0)
                throw new ArgumentException($"Длина входных бит должна быть кратна {k}");

            int blocksCount = inputLength / k;
            bool[] output = new bool[blocksCount * n];

            // Построение матрицы P для (9,5)
            int[,] P = BuildPMatrix(r, k);

            for (int block = 0; block < blocksCount; block++)
            {
                // Извлекаем информационные биты
                bool[] infoBits = new bool[k];
                for (int i = 0; i < k; i++)
                    infoBits[i] = inputBits[block * k + i];

                // Вычисляем проверочные биты
                bool[] parityBits = ComputeParityBits(infoBits, P, r, k);

                // Формируем кодовое слово
                for (int i = 0; i < k; i++)
                    output[block * n + i] = infoBits[i];
                for (int i = 0; i < r; i++)
                    output[block * n + k + i] = parityBits[i];
            }

            return output;
        }
        public static bool[] HammingDecode(bool[] encodedBits, int k, int r, int n)
        {
            int blocksCount = encodedBits.Length / n;
            bool[] output = new bool[blocksCount * k];

            int[,] H = BuildHMatrix(r, k, n);

            for (int block = 0; block < blocksCount; block++)
            {
                // Извлекаем кодовое слово
                bool[] codeWord = new bool[n];
                for (int i = 0; i < n; i++)
                    codeWord[i] = encodedBits[block * n + i];

                // Вычисляем синдром
                int[] syndrome = ComputeSyndrome(codeWord, H, r, n);

                // Исправляем ошибку если нужно
                int errorPos = FindErrorPosition(syndrome, H, n, r);
                if (errorPos >= 0)
                {
                    codeWord[errorPos] = !codeWord[errorPos];
                }

                // Извлекаем информационные биты
                for (int i = 0; i < k; i++)
                    output[block * k + i] = codeWord[i];
            }

            return output;
        }
        public static bool[] ComputeParityBits(bool[] infoBits, int[,] P, int r, int k)
        {
            bool[] parity = new bool[r];
            for (int i = 0; i < r; i++)
            {
                int sum = 0;
                for (int j = 0; j < k; j++)
                {
                    if (P[i, j] == 1 && infoBits[j])
                        sum++;
                }
                parity[i] = (sum % 2) == 1;
            }
            return parity;
        }
        public static int[,] BuildPMatrix(int r, int k)
        {
            int[,] P = new int[r, k];
            int count = 0;
            int num = 3;

            while (count < k)
            {
                if (BitCount(num) >= 2)
                {
                    for (int i = 0; i < r; i++)
                    {
                        int bit = (num >> (r - 1 - i)) & 1;
                        P[i, count] = bit;
                    }
                    count++;
                }
                num++;
            }
            return P;
        }
        public static int[,] BuildHMatrix(int r, int k, int n)
        {
            int[,] H = new int[r, n];
            int[,] P = BuildPMatrix(r, k);

            for (int i = 0; i < r; i++)
                for (int j = 0; j < k; j++)
                    H[i, j] = P[i, j];

            for (int i = 0; i < r; i++)
                H[i, k + i] = 1;

            return H;
        }
        public static int[] ComputeSyndrome(bool[] codeWord, int[,] H, int r, int n)
        {
            int[] syndrome = new int[r];
            for (int i = 0; i < r; i++)
            {
                int sum = 0;
                for (int j = 0; j < n; j++)
                    if (H[i, j] == 1 && codeWord[j])
                        sum++;
                syndrome[i] = sum % 2;
            }
            return syndrome;
        }
        public static int FindErrorPosition(int[] syndrome, int[,] H, int n, int r)
        {
            for (int col = 0; col < n; col++)
            {
                bool match = true;
                for (int i = 0; i < r; i++)
                    if (H[i, col] != syndrome[i])
                    {
                        match = false;
                        break;
                    }
                if (match) return col;
            }
            return -1;
        }
        public static int BitCount(int x)
        {
            int c = 0;
            while (x != 0)
            {
                c += x & 1;
                x >>= 1;
            }
            return c;
        }
        public static void TestErrorPacketsNewFormat(bool[] originalBits, bool[] encodedBits, bool[] interleavedBits,
                                                   int cols, int k, int r, int n)
        {
            int[] packetLengths = { 3, 4, 5 };
            int experimentsPerLength = 40;

            Random rnd = new Random();
            double[] errorPercentages = new double[packetLengths.Length];

            for (int i = 0; i < packetLengths.Length; i++)
            {
                int packetLength = packetLengths[i];
                int totalErrorBits = 0;

                Console.WriteLine($"\nВнесем пакет ошибок длиной {packetLength} бит");

                for (int exp = 0; exp < experimentsPerLength; exp++)
                {
                    // Создаем копию перемеженных битов
                    bool[] transmittedWithInterleaving = (bool[])interleavedBits.Clone();

                    // Генерируем случайную позицию для пакета ошибок
                    int errorStart = rnd.Next(0, transmittedWithInterleaving.Length - packetLength);

                    // Вносим пакет ошибок
                    for (int j = 0; j < packetLength; j++)
                        transmittedWithInterleaving[errorStart + j] = !transmittedWithInterleaving[errorStart + j];

                    // Деперемежение
                    bool[] deinterleavedBits = BlockDeinterleave(transmittedWithInterleaving, cols);

                    // Декодирование Хемминга
                    bool[] decodedWithInterleaving = HammingDecode(deinterleavedBits, k, r, n);

                    // Подсчет ошибок
                    int errorCount = CountBitErrors(originalBits, decodedWithInterleaving);
                    totalErrorBits += errorCount;

                    // Вывод подробной информации для первого эксперимента
                    if (exp == 0)
                    {
                        Console.WriteLine($"Ошибка с позиции {errorStart}, длина {packetLength}");
                        Console.WriteLine($"Строка с ошибками (биты после перемежения, в которые внесены ошибки):");
                        Console.WriteLine(BitsToString(transmittedWithInterleaving, 0, transmittedWithInterleaving.Length));

                        // Получаем искаженные информационные биты (без коррекции)
                        bool[] distortedInfoBits = ExtractInfoBitsFromEncoded(deinterleavedBits, k, n);
                        Console.WriteLine($"Строка с ошибками (только информационные биты + до деперемежения):");
                        Console.WriteLine(BitsToString(distortedInfoBits, 0, distortedInfoBits.Length));

                        Console.WriteLine($"Исправленное сообщение:");
                        Console.WriteLine(BitsToString(decodedWithInterleaving, 0, decodedWithInterleaving.Length));
                    }
                }

                // Статистика для текущей длины пакета
                double avgErrorPercentage = (double)totalErrorBits / (experimentsPerLength * originalBits.Length) * 100;
                errorPercentages[i] = avgErrorPercentage;
                //Console.WriteLine($"Средний процент неисправленных бит при пакетной ошибке длиной {packetLength} бит (по {experimentsPerLength} попыткам): {avgErrorPercentage:F2}%");
            }

            Console.WriteLine();
            double avgEfficiency = 0;
            for (int i = 0; i < packetLengths.Length; i++)
            {
                Console.WriteLine($"Средний % исправленных бит при пакетной ошибке длиной {packetLengths[i]} бит (по {experimentsPerLength} попыткам): {100 - errorPercentages[i]:F2}%");
                avgEfficiency += (100 - errorPercentages[i]);
            }
            avgEfficiency /= packetLengths.Length;

            Console.WriteLine($"\nСредняя эффективность восстановления: {avgEfficiency:F2}%");
        }

        // Извлекает информационные биты из закодированного сообщения (без коррекции ошибок)
        public static bool[] ExtractInfoBitsFromEncoded(bool[] encodedBits, int k, int n)
        {
            int blocksCount = encodedBits.Length / n;
            bool[] infoBits = new bool[blocksCount * k];

            for (int block = 0; block < blocksCount; block++)
            {
                for (int i = 0; i < k; i++)
                {
                    infoBits[block * k + i] = encodedBits[block * n + i];
                }
            }

            return infoBits;
        }

        // Подсчет количества различающихся битов
        public static int CountBitErrors(bool[] arr1, bool[] arr2)
        {
            int errorCount = 0;
            int minLength = Math.Min(arr1.Length, arr2.Length);
            for (int i = 0; i < minLength; i++)
            {
                if (arr1[i] != arr2[i])
                    errorCount++;
            }
            return errorCount;
        }

        public static bool CompareBitArrays(bool[] arr1, bool[] arr2)
        {
            if (arr1.Length != arr2.Length) return false;
            for (int i = 0; i < arr1.Length; i++)
                if (arr1[i] != arr2[i]) return false;
            return true;
        }

        public static string BitsToString(bool[] bits, int start, int length)
        {
            StringBuilder sb = new StringBuilder();
            int end = Math.Min(start + length, bits.Length);
            for (int i = start; i < end; i++)
            {
                sb.Append(bits[i] ? '1' : '0');
            }
            return sb.ToString();
        }
    }
}