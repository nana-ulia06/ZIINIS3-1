using System.Text;
namespace LR4
{
    public class Program
    {
        private static void Main(string[] args)
        {
            Console.Write("Введите название файла: ");
            string path = Console.ReadLine().Trim();

            string text;
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл не найден: " + path);
                return;
            }
            text = File.ReadAllText(path, Encoding.UTF8);

            //Формируем информ сообщение
            string bitMessage = TextToBinaryASCII(text);

            Console.WriteLine("\nИсходное текстовое сообщение:");
            Console.WriteLine(text);
            Console.WriteLine($"\nБинарное сообщение (длина k): {bitMessage} ({bitMessage.Length} бит)");
            int k = bitMessage.Length;

            //Выбор r: минимальное r такое, что 2^r - r - 1 >= k
            int r = ChooseMinimalR(k);
            int n = k + r;
            Console.WriteLine($"\nВыбраны параметры: k = {k}, r = {r}, n = k + r = {n}");

            //Построение подматрицы P' (r x k)
            int[,] P = BuildPMatrix(r, k);

            //Построим матрицу H = [P' | I_r] размера r x n (столбцы: сначала P' (k столбцов), потом I_r (r столбцов))
            int[,] H = BuildHMatrix(P, r, k);

            //Вычисление избыточных символов Xr
            int[] Xk = bitMessage.Select(c => c == '1' ? 1 : 0).ToArray();
            int[] Xr = ComputeRedundantSymbolsFromXk(P, Xk, r, k);

            //Формирование слова Xn = [Xk | Xr]
            int[] Xn = new int[n];
            for (int i = 0; i < k; i++) Xn[i] = Xk[i];
            for (int i = 0; i < r; i++) Xn[k + i] = Xr[i];

            Console.WriteLine("\nСформировано кодовое слово Xn:");
            Console.WriteLine("Xk = " + string.Join("", Xk));
            Console.WriteLine("Xr = " + string.Join("", Xr));
            Console.WriteLine("Xn = " + string.Join("", Xn));

            //Моделирование получения Yn с 0,1,2 ошибками
            Random rnd = new Random();

            for (int errors = 0; errors <= 2; errors++)
            {
                // создаём копию Xn
                int[] Yn = (int[])Xn.Clone();
                List<int> errorPositions = new List<int>();

                // если errors > 0, выбираем случайные уникальные позиции
                if (errors > 0)
                {
                    HashSet<int> chosen = new HashSet<int>();
                    while (chosen.Count < errors)
                    {
                        int pos = rnd.Next(0, n); // позиция от 0 до n-1
                        chosen.Add(pos);
                    }
                    foreach (var pos in chosen)
                    {
                        Yn[pos] = 1 - Yn[pos]; // переворачиваем бит
                        errorPositions.Add(pos);
                    }
                    errorPositions.Sort();
                }

                Console.WriteLine($"\nКоличество ошибок = {errors}");
                Console.WriteLine("Позиции ошибок: " + (errorPositions.Count == 0 ? "нет" : string.Join(", ", errorPositions)));
                Console.WriteLine("Yn = " + string.Join("", Yn));

                int[] Yk = new int[k];
                for (int i = 0; i < k; i++)
                    Yk[i] = Yn[i];

                //Из Yn извлекаем Yr (принятые избыточные) и вычисляем Yr' (согласно H и Yn)
                int[] Yr = new int[r];
                for (int i = 0; i < r; i++) Yr[i] = Yn[k + i];

                int[] YrPrime = ComputeYrPrimeFromYk(P, Yk, r, k); // Пересчитываем из информационной части
                Console.WriteLine("Yr (принятые проверочные биты) = " + string.Join("", Yr));
                Console.WriteLine("Yr' (пересчитанные проверочные биты) = " + string.Join("", YrPrime));

                // ★★★★ ПРАВИЛЬНОЕ ВЫЧИСЛЕНИЕ СИНДРОМА ★★★★
                int[] S = ComputeSyndrome(H, Yn, r, n);
                Console.WriteLine("S (синдром) = " + string.Join("", S));

                //// Альтернативный способ проверки синдрома - через XOR избыточных битов
                //int[] S_alt = new int[r];
                //for (int i = 0; i < r; i++)
                //    S_alt[i] = (Yr[i] ^ YrPrime[i]);
                //Console.WriteLine("S (альтернативный расчет) = " + string.Join("", S_alt));

                bool syndromeZero = S.All(b => b == 0);
                if (syndromeZero)
                {
                    Console.WriteLine("Синдром равен нулю -> ошибок не обнаружено.");
                }
                else
                {
                    // Ищем позицию ошибки: находим столбец H, равный S
                    int errorPos = FindColumnMatchingSyndrome(H, S, n, r, k);
                    if (errorPos >= 0)
                    {
                        Console.WriteLine($"Синдром соответствует столбцу H => обнаружена одиночная ошибка в позиции {errorPos}.");

                        // Исправляем ошибку
                        int[] YnCorrected = (int[])Yn.Clone();
                        YnCorrected[errorPos] = 1 - YnCorrected[errorPos];
                        Console.WriteLine("Yn_corrected = " + string.Join("", YnCorrected));

                        // Проверяем исправление
                        int[] S_after = ComputeSyndrome(H, YnCorrected, r, n);
                        Console.WriteLine("Синдром после исправления = " + string.Join("", S_after));
                        Console.WriteLine("Исправление " + (S_after.All(b => b == 0) ? "успешно." : "не удалось."));
                    }
                    else
                    {
                        Console.WriteLine("Обнаружена множественная ошибка (>=2 ошибок)");
                    }
                }
            }

            // Вывод матриц и итогов
            Console.WriteLine("\nПроверочная матрица H (r x n):");
            PrintMatrix(H, r, n, k);
        }

        // Перевод текста в бинарную строку ASCII 8-bit на символ
        static string TextToBinaryASCII(string text)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in text)
            {
                int val = (int)c;
                // кодируем как 8-битный ASCII/Unicode-младший байт
                string bin = Convert.ToString(val & 0xFF, 2).PadLeft(8, '0');
                sb.Append(bin);
            }
            return sb.ToString();
        }

        // Выбор минимального r по условию 2^r - r - 1 >= k
        static int ChooseMinimalR(int k)
        {
            int r = 1;
            while (true)
            {
                // вычислим 2^r - r - 1
                long available = (1L << r) - r - 1;
                if (available >= k) return r;
                r++;
                if (r > 60) throw new Exception("Не удалось подобрать r (слишком большое k).");
            }
        }

        // Построение P' (r x k) по описанию: перебираем числа 1..2^r-1, исключаем те, у которых вес=1, берём первые k
        static int[,] BuildPMatrix(int r, int k)
        {
            int[,] P = new int[r, k];
            int count = 0;
            int num = 1;
            int limit = (1 << r);
            while (count < k && num < limit)
            {
                int wt = BitCount(num);
                if (wt >= 2)
                {
                    // представить num в двоичном виде и дополнить до r бит
                    for (int i = 0; i < r; i++)
                    {
                        // порядок: i=0 — старший (MSB)? Нужно согласовать — возьмём MSB в строку 0 (как в примере).
                        // возьмём бит с позиции (r-1-i)
                        int bit = ((num >> (r - 1 - i)) & 1);
                        P[i, count] = bit;
                    }
                    count++;
                }
                num++;
            }

            if (count < k)
                throw new Exception("Не удалось заполнить P' нужным количеством столбцов при данном r.");

            return P;
        }

        // Счётчик единичных битов
        static int BitCount(int x)
        {
            int c = 0;
            while (x != 0)
            {
                c += x & 1;
                x >>= 1;
            }
            return c;
        }

        // Построение H = [P' | I_r]
        static int[,] BuildHMatrix(int[,] P, int r, int k)
        {
            int n = k + r;
            int[,] H = new int[r, n];
            // P' (r x k)
            for (int i = 0; i < r; i++)
                for (int j = 0; j < k; j++)
                    H[i, j] = P[i, j];

            // I_r (r x r) — размещаем в столбцах k..k+r-1
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < r; j++)
                {
                    H[i, k + j] = (i == j) ? 1 : 0;
                }
            }

            return H;
        }

        // Вычисление Xr из Xk: для каждой строки i (0..r-1) считаем сумму по j (Xk[j] & P[i,j]) mod 2
        static int[] ComputeRedundantSymbolsFromXk(int[,] P, int[] Xk, int r, int k)
        {
            int[] Xr = new int[r];
            for (int i = 0; i < r; i++)
            {
                int sum = 0;
                for (int j = 0; j < k; j++)
                {
                    if (P[i, j] == 1 && Xk[j] == 1) sum++;
                }
                Xr[i] = sum % 2;
            }
            return Xr;
        }

        // Вычисление синдрома S = H * Yn^T (правильный способ)
        static int[] ComputeSyndrome(int[,] H, int[] Yn, int r, int n)
        {
            int[] S = new int[r];
            for (int i = 0; i < r; i++)
            {
                int sum = 0;
                for (int j = 0; j < n; j++)
                {
                    if (H[i, j] == 1 && Yn[j] == 1)
                        sum++;
                }
                S[i] = sum % 2;
            }
            return S;
        }

        // Вычисление пересчитанных избыточных битов из информационной части Yn
        static int[] ComputeYrPrimeFromYk(int[,] P, int[] Yk, int r, int k)
        {
            int[] YrPrime = new int[r];
            for (int i = 0; i < r; i++)
            {
                int sum = 0;
                for (int j = 0; j < k; j++)
                {
                    if (P[i, j] == 1 && Yk[j] == 1)
                        sum++;
                }
                YrPrime[i] = sum % 2;
            }
            return YrPrime;
        }

        // Поиск столбца H, совпадающего с синдромом S; возвращает позицию столбца (0..n-1) или -1 если нет совпадения
        static int FindColumnMatchingSyndrome(int[,] H, int[] S, int n, int r, int k)
        {
            for (int col = 0; col < n; col++)
            {
                bool match = true;
                for (int i = 0; i < r; i++)
                {
                    if (H[i, col] != S[i])
                    {
                        match = false;
                        break;
                    }
                }
                if (match) return col;
            }
            return -1;
        }

        static void PrintMatrix(int[,] M, int rows, int cols, int k)
        {
            // напечатаем построчно, добавив разделение между P' и I
            for (int i = 0; i < rows; i++)
            {
                StringBuilder sb = new StringBuilder();
                for (int j = 0; j < cols; j++)
                {
                    sb.Append(M[i, j]);
                    if (j == k - 1) sb.Append(" | ");
                }
                Console.WriteLine(sb.ToString());
            }
        }
    }
}