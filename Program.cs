using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cs_homework10
{
    public interface ICipher
    {
        string Encode(string text);
        string Decode(string text);
    }

    public class ACipher : ICipher
    {
        private string[] alphabets =
        {
            "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ",
            "абвгдеёжзийклмнопрстуфхцчшщъыьэюя",
            "ABCDEFGHIJKLMNOPQRSTUVWXYZ",
            "abcdefghijklmnopqrstuvwxyz"
        };

        public string Encode(string text)
        {
            return ShiftText(text, 1);
        }

        public string Decode(string text)
        {
            return ShiftText(text, -1);
        }

        private string ShiftText(string text, int shift)
        {
            char[] result = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
            {
                result[i] = ShiftChar(text[i], shift);
            }

            return new string(result);
        }

        private char ShiftChar(char symbol, int shift)
        {
            foreach (string alphabet in alphabets)
            {
                int index = alphabet.IndexOf(symbol);
                if (index != -1)
                {
                    int newIndex = (index + shift + alphabet.Length) % alphabet.Length;
                    return alphabet[newIndex];
                }
            }

            return symbol;
        }
    }

    public class BCipher : ICipher
    {
        private string[] alphabets =
        {
            "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ",
            "абвгдеёжзийклмнопрстуфхцчшщъыьэюя",
            "ABCDEFGHIJKLMNOPQRSTUVWXYZ",
            "abcdefghijklmnopqrstuvwxyz"
        };

        public string Encode(string text)
        {
            return MirrorText(text);
        }

        public string Decode(string text)
        {
            return MirrorText(text);
        }

        private string MirrorText(string text)
        {
            char[] result = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
            {
                result[i] = MirrorChar(text[i]);
            }

            return new string(result);
        }

        private char MirrorChar(char symbol)
        {
            foreach (string alphabet in alphabets)
            {
                int index = alphabet.IndexOf(symbol);
                if (index != -1)
                {
                    int mirroredIndex = alphabet.Length - 1 - index;
                    return alphabet[mirroredIndex];
                }
            }

            return symbol;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {

            string input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                input = "Привет, мир! ABC";
            }

            ICipher aCipher = new ACipher();
            string aEncoded = aCipher.Encode(input);
            string aDecoded = aCipher.Decode(aEncoded);

            Console.WriteLine("ACipher (сдвиг на +1)");
            Console.WriteLine("Зашифровано:  " + aEncoded);
            Console.WriteLine("Расшифровано: " + aDecoded);

            ICipher bCipher = new BCipher();
            string bEncoded = bCipher.Encode(input);
            string bDecoded = bCipher.Decode(bEncoded);

            Console.WriteLine("BCipher (зеркальная замена)");
            Console.WriteLine("Зашифровано:  " + bEncoded);
            Console.WriteLine("Расшифровано: " + bDecoded);

            Console.ReadLine();
        }
    }
}
