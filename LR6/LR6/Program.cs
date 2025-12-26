using System;

class CyclicCode
{
    public static int[] ComputeResidueSilent(int[] masXn, int[] masXr) //нахождение остатка
    {
        int n = masXn.Length;
        int m = masXr.Length;
        int end = n - m + 1;
        int[] work = new int[n];
        Array.Copy(masXn, work, n);

        for (int i = 0; i < end; i++)
        {
            if (work[i] == 1)
            {
                for (int j = 0; j < m; j++)
                {
                    work[i + j] = (work[i + j] + masXr[j]) % 2;
                }
            }
        }

        return work;
    }
    public static int[] AddingMasMod2(int[] mas1, int[] mas2, int pos)
    {
        int end = pos + mas2.Length;

        for (int i = pos; i < end; i++)
        {
            mas1[i] = (mas1[i] + mas2[i - pos]) % 2;
        }
        return mas1;
    }
    public static int[] Shift(int[] shiftMas, int[] mas, int r) //формирование слова Хн из Хк
    {
        for (int i = 0; i < mas.Length; i++)
        {
            shiftMas[i] = mas[i];
        }
        return shiftMas;
    }
    public static int[] StrInMas(int[] mas, string str)
    {
        for (int i = 0; i < str.Length; i++)
        {
            if (str[i] == '1')
                mas[i] = 1;
            else mas[i] = 0;
        }
        return mas;
    }
    static int[,] CreateGenerationMatrix(int[,] generationMatrix, int[] mas, int k, int n)
    {
        for (int i = 0; i < n; i++)
        {
            if (i < mas.Length)
            {
                generationMatrix[0, i] = mas[i];
            }
            else
            {
                generationMatrix[0, i] = 0;
            }
        }

        for (int i = 1; i < k; i++)
        {
            for (int j = 0; j < n - 1; j++)
            {
                generationMatrix[i, j + 1] = generationMatrix[i - 1, j];
            }
            generationMatrix[i, 0] = generationMatrix[i - 1, n - 1];
        }

        return generationMatrix;
    }
    static int[,] CreateCanonicalMatrix(int[,] generationMatrix, int k, int n)
    {
        for (int i = 0; i < k; i++)
        {
            int i2 = i + 1;
            for (int j = i + 1; j < k; j++)
            {
                if (generationMatrix[i, j] == 1)
                {
                    for (; i2 < k; i2++)
                    {
                        bool repeat = false;
                        if (generationMatrix[i2, j] == 1)
                        {
                            for (int j2 = j - 1; j2 > 0; j2--)
                            {
                                if (generationMatrix[i2, j2] == 1)
                                {
                                    repeat = true;
                                }
                            }
                            if (repeat)
                                continue;
                            //Console.WriteLine(i + " " + i2);
                            AddingLinesMatrixMod2(generationMatrix, i, i2, n);
                            i2++;
                            break;
                        }
                    }
                }
            }
        }

        return generationMatrix;
    }
    static int[,] CreateCheckMatrix(int[,] checkMatrix, int[,] generationMatrix, int k, int n)
    {
        int r = n - k;

        for (int i = 0; i < k; i++)
        {
            for (int j = 0; j < r; j++)
            {
                checkMatrix[i, j] = generationMatrix[i, k + j];
            }
        }

        for (int i = k; i < n; i++)
        {
            for (int j = 0; j < r; j++)
            {
                if (j == i - k)
                {
                    checkMatrix[i, j] = 1;
                }
                else
                {
                    checkMatrix[i, j] = 0;
                }
            }
        }

        return checkMatrix;
    }
    public static int[,] AddingLinesMatrixMod2(int[,] matrix, int str1, int str2, int lengthString)
    {
        for (int i = 0; i < lengthString; i++)
        {
            matrix[str1, i] = (matrix[str1, i] + matrix[str2, i]) % 2;
        }
        return matrix;
    }
    public static void OutMatrix(int[,] matrix, int k, int n)
    {
        for (int i = 0; i < k; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write(matrix[i, j]);
            }
            Console.WriteLine();
        }
    }
    public static void OutMass(int[] mas)
    {
        for (int i = 0; i < mas.Length; i++)
        {
            Console.Write(mas[i]);
        }

    }
    public static void OutMassInline(int[] mas)
    {
        for (int i = 0; i < mas.Length; i++)
        {
            Console.Write(mas[i]);
        }
        Console.Write("  ");
    }
    static void Main()
    {
        Console.WriteLine("r=5, g(x)=x^5 + x^3 + 1");

        string Xk = "101010";
        string Xr = "101001";

        int k = 6;
        int r = 5;
        int n = k + r;

        int[] arrXk = new int[k];
        StrInMas(arrXk, Xk);
        int[] arrXr = new int[Xr.Length];
        StrInMas(arrXr, Xr);

        Console.WriteLine($"Xk = {Xk}, k = {k}, n = {r+k}");

        int[,] genMatrix = new int[k, n];
        CreateGenerationMatrix(genMatrix, arrXr, k, n);

        CreateCanonicalMatrix(genMatrix, k, n);

        Console.WriteLine("Mатрица в каноническом виде G(11,6)");
        OutMatrix(genMatrix, k, n);

        int[,] checkMatrix = new int[n, r];
        CreateCheckMatrix(checkMatrix, genMatrix, k, n);

        Console.WriteLine("\nПорождающая матрица H:");
        OutMatrix(checkMatrix, n, r);

        int[] arrXn = new int[n];
        Shift(arrXn, arrXk, r);

        int[] prov = ComputeResidueSilent(arrXn, arrXr);
        for (int j=0;j<r;j++)
        {
            arrXn[k + j] = prov[k + j];
        }

        Console.Write("\nКодовое слово Xn = ");
        OutMass(arrXn);

        Random random = new Random();

        for (int errCount = 0; errCount <= 2; errCount++)
        {
            Console.WriteLine($"\nКоличество ошибок = {errCount}");

            int[] Yn = new int[n];
            Array.Copy(arrXn, Yn, n);

            var position = new HashSet<int>();
            while (position.Count < errCount)
            {
                int p = random.Next(0, n);
                position.Add(p);
            }

            if (position.Count!=0)
            {
                Console.WriteLine($"Ошибки в битах: {string.Join(", ", position.OrderBy(x => x))}");
            }

            int[] En = new int[n];
            foreach (var p in position)
            {
                En[p] = 1;
                Yn[p] = (Yn[p] + 1) % 2;
            }

            Console.Write("Полученное сообщение Yn = ");
            OutMassInline(Yn);

            int[] YnSyn = new int[n];
            Array.Copy(Yn, YnSyn, n);
            int[] provYn = ComputeResidueSilent(YnSyn, arrXr);

            int[] syndrome = new int[r];
            int kYn = k;
            for (int j = 0;j<r;j++)
            {
                syndrome[j] = provYn[kYn + j];
            }

            Console.Write("\nСиндром S = ");
            OutMassInline(syndrome);

            int matchIndex = -1;
            for (int i=0;i<n;i++)
            {
                int match = 0;
                for (int j=0;j<r;j++)
                {
                    if (checkMatrix[i, j] == syndrome[j])
                        match++;
                }
                if (match == r)
                {
                    matchIndex = i;
                    break;
                }
            }

            if (matchIndex == -1)
            {
                if (errCount == 0 && syndrome.All(b=>b==0))
                {
                    Console.WriteLine("\nS = 0. Ошибок нет");
                }
                else
                {
                    Console.WriteLine("\nS не равен 0. Обнаружено больш еодной ошибки.");
                }
            }
            else
            {
                Console.WriteLine($"\nОшибка в бите = {matchIndex}");

                int[] errFound = new int[n];
                errFound[matchIndex] = 1;
                Console.Write("En: ");
                OutMassInline(errFound);

                int[] corrected = new int[n];
                Array.Copy(Yn, corrected, n);
                corrected[matchIndex] = (corrected[matchIndex] + 1) % 2;
                Console.Write("\nПосле исправления: ");
;
                bool success = corrected.SequenceEqual(arrXn);
                Console.WriteLine(success ? "OK" : "Not OK");
            }
        }
    }
}
