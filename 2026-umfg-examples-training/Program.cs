using System.Diagnostics;
using System.Security.Cryptography;

namespace _2026_umfg_examples_training
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Stopwatch timer = Stopwatch.StartNew();

            const string letter = "NAUu0uwAh3eSc1mudS2S7u2yUA";

            string key = RandomNumberGenerator.GetString(letter, 5);
            string? password = "";

            Console.WriteLine(key);

            do
            {
                Console.WriteLine("Insira o código:");
                password = Console.ReadLine();

                if (timer.Elapsed.TotalSeconds >= 30)
                {
                    Console.WriteLine("Tempo esgotado!");
                    break;
                }

            } while (password != key);

            timer.Stop();

            if (password == key && timer.Elapsed.TotalSeconds < 30)
                Console.WriteLine("Acesso liberado!");
            else
                Console.WriteLine("Acesso negado!");

            Console.WriteLine($"Timer: {timer.Elapsed:hh\\:mm\\:ss\\.fff}");
        }
    }
}