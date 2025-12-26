using lab2;

public class Program
{
    private static void Main(string[] args)
    {
        Entropy entrCalculator = new Entropy();

        Console.WriteLine("Введите название файла (deu): ");//1
        string filename1 = Console.ReadLine();

        string text;
        try
        {
            text = entrCalculator.ReadFromFile(filename1);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }

        Console.WriteLine("Введите название файла (serb): ");
        string filename2 = Console.ReadLine();

        string text2;
        try
        {
            text2 = entrCalculator.ReadFromFile(filename2);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }

        double entropy1 = entrCalculator.CalculateEntropy(text);
        Console.WriteLine($"\nЭнтропия текста (deutch): {entropy1}");

        double entropy2 = entrCalculator.CalculateEntropy(text2);
        Console.WriteLine($"\nЭнтропия текста (serb): {entropy2}");

        Console.WriteLine("\nВведите название файла (bin): ");
        string binaryFile = Console.ReadLine();

        string bintext = entrCalculator.ReadFromFile(binaryFile);
        double binaryEntropy = entrCalculator.CalculateBinaryEntropy(binaryFile);
        try
        {
            binaryEntropy = entrCalculator.CalculateBinaryEntropy(binaryFile);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }
        Console.WriteLine($"\nЭнтропия бинарного алфавита: {binaryEntropy}");

        double infoCount1 = entrCalculator.CalculateInfo(entropy1, text.Length);
        double infoCount2 = entrCalculator.CalculateInfo(entropy2, text2.Length);
        double infoCount3 = entrCalculator.CalculateInfo(binaryEntropy, bintext.Length);

        Console.WriteLine($"\nКоличество информации в ФИО (deu): {infoCount1}");
        Console.WriteLine($"\nКоличество информации в ФИО (serb): {infoCount2}");
        Console.WriteLine($"\nКоличество информации в ФИО (bin): {infoCount3}");

        Console.WriteLine("\nВведите вероятность ошибки (0.1, 0.5, 1): ");
        double errorProbab = Convert.ToDouble(Console.ReadLine());

        double effEntrEng = entrCalculator.EffectiveEntropy(entropy1, errorProbab);
        double effEntrRus = entrCalculator.EffectiveEntropy(entropy2, errorProbab);
        double effEntrBin = entrCalculator.EffectiveEntropy(binaryEntropy, errorProbab);

        double effInfoCount1 = entrCalculator.CalculateInfo(effEntrEng, text.Length);
        double effInfoCount2 = entrCalculator.CalculateInfo(effEntrEng, text2.Length);
        double effInfoCount3 = entrCalculator.CalculateInfo(effEntrEng, binaryFile.Length);

        Console.WriteLine($"\nКоличество информации с учетом ошибок (deu): {effInfoCount1}");
        Console.WriteLine($"\nКоличество информации с учетом ошибок (serb): {effInfoCount2}");
        Console.WriteLine($"\nКоличество информации с учетом ошибок (bin): {effInfoCount3}");
    }
}