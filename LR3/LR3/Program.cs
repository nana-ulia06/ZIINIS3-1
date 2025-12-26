using System.Text;
namespace LR3
{
    public class Program
    {
        private static void Main(string[] args)
        {
            string path1 = "fio_deu.txt";
            string path2 = "fio_serb.txt";
            string text = File.ReadAllText(path1, Encoding.UTF8);
            string text1 = File.ReadAllText(path2, Encoding.UTF8);

            byte[] bytesToEncode1 = Encoding.UTF8.GetBytes(text);
            string encodedText1 = Convert.ToBase64String(bytesToEncode1);

            if (File.Exists("base64.txt"))
            {
                File.Delete("base64.txt");
            }

            string path3 = "base64.txt";
            File.WriteAllText(path3, encodedText1);

            byte[] bytesToEncode2 = Encoding.UTF8.GetBytes(text1);
            string encodedText2 = Convert.ToBase64String(bytesToEncode2);

            if (File.Exists("base64_2.txt"))
            {
                File.Delete("base64_2.txt");
            }

            string path4 = "base64_2.txt";
            File.WriteAllText(path4, encodedText2);

            Console.WriteLine("Your files are ready!");

            //2
            Entropy calc = new Entropy();

            Console.WriteLine("\nentropy of alphabets");

            double entropy1 = calc.CalculateEntropyS(text);
            double entropy2 = calc.CalculateEntropyH(text);
            double redundancy1 = calc.CalculateRedundancy(entropy1, entropy2)*100;

            double entropy5 = calc.CalculateEntropyS(encodedText1);
            double entropy6 = calc.CalculateEntropyH(encodedText1);
            double redundancy3 = calc.CalculateRedundancy(entropy5, entropy6)*100;

            Console.WriteLine("\n--- Deutch ABC before base64 ---");
            Console.WriteLine($"entropy Shannon = {entropy1}");
            Console.WriteLine($"entropy Hartly = {entropy2}");
            Console.WriteLine($"redundancy of abs = {redundancy1}");

            Console.WriteLine("\n--- Deutch ABC after base64 ---");
            Console.WriteLine($"entropy Shannon = {entropy5}");
            Console.WriteLine($"entropy Hartly = {entropy6}");
            Console.WriteLine($"redundancy of abs = {redundancy3}");

            //3
            XORFunc xor = new XORFunc();

            string surname = "Duzhik";
            string name = "Uliana";

            byte[] surnameBytes = Encoding.ASCII.GetBytes(surname);
            byte[] nameBytes = Encoding.ASCII.GetBytes(name);

            byte[] asciiResult = xor.XorBuffers(surnameBytes, nameBytes);

            string base64Surname = Convert.ToBase64String(Encoding.ASCII.GetBytes(surname));
            string base64Name = Convert.ToBase64String(Encoding.ASCII.GetBytes(name));
            byte[] base64result = xor.XorBuffers(Encoding.ASCII.GetBytes(base64Surname),
                Encoding.ASCII.GetBytes(base64Name));

            byte[] doubleXor = xor.XorBuffers(asciiResult, Encoding.ASCII.GetBytes(name));
            Console.WriteLine($"\naXORbXORb в сравнении с a: {Encoding.ASCII.GetBytes(surname).SequenceEqual(doubleXor)}");

            Console.WriteLine($"\nsurname: {surname}. бинарный формат: 10001000111010101111010011010000110100101101011");
            Console.WriteLine($"name: {name}. бинарный формат: 10101010110110001101001011000010110111001100001");
            Console.WriteLine("aXORb. бинарный формат: 100010001100100010011000010010000011100001010");
            Console.WriteLine("aXORbXORb. бинарный формат: 10001000111010101111010011010000110100101101011");
        }
    }
}