using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Lab_1_Romanov_K_S_Bpi_24_01_2
{
    class Program
    {
        #region ReadFile
        static string ReadFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                    return File.ReadAllText(filePath, Encoding.UTF8);
                else
                {
                    Console.WriteLine("Файл не найден!");
                    return null;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Ошибка при чтении файла: {e.Message}");
                return null;
            }
        }
        #endregion
        #region Valid
        static string Valid(string mesg)
        {
            Console.WriteLine(mesg);
            bool flag = false;
            string words = "";
            while (!flag)
            {
                try
                {
                    words = (Console.ReadLine());
                    if (words.Length > 0)
                        flag = true;
                    else
                        Console.WriteLine("Вы не ввели текст");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
            return words;

        }
        #endregion
        #region Prefix
        static int[] Prefix_f(string words)
        {
            int n = words.Length;
            int[] p = new int[n];

            for (int i = 1; i < n; i++)
            {
                int j = p[i - 1];

                while (j > 0 && words[i] != words[j])
                    j = p[j - 1];

                if (words[i] == words[j])
                    j++;

                p[i] = j;
            }

            return p;
        }
        #endregion
        #region Knut_Moris_Pratt
        static object Knut(string words, string word)
        {

            int[] p = Prefix_f(words);
            int j = 0;
            object ress = "Не найден";
            for (int i = 0; i < words.Length; i++)
            {
                while (j > 0 && words[i] != word[j])
                    j = p[j - 1];

                if (words[i] == word[j])
                    j++;

                if (j == word.Length)
                {
                    ress = i - word.Length + 1;
                    return ress;
                }
                string wd = "_";
                int dlin = i;
                if (j > 0)
                {
                    wd = "";
                }
                if (j > 1)
                {
                    dlin -= j - 1;
                }
                for (int u = 0; u < j; u++)
                {

                    wd += word[u];

                }
                Console.WriteLine(words);
                Console.WriteLine(new string(' ', dlin) + wd);
            }


            return ress;
        }
        #endregion
        #region Boyer_Mura
        static object Boyer(string words, string word)
        {

            object ress_1 = "не найдено";
            Dictionary<char, int> last_vhog = new Dictionary<char, int>();
            for (int i = 0; i < word.Length; i++)
            {
                last_vhog[word[i]] = i;
            }
            Console.WriteLine(words);
            Console.WriteLine(word);
            for (int i = 0; i <= words.Length - word.Length;)
            {
                int j = word.Length - 1;
                while (j >= 0 && words[i + j] == word[j]) j--;
                if (j < 0)
                {
                    ress_1 = i;
                    return ress_1;
                }

                char no_char = words[i + j];
                int shift = last_vhog.ContainsKey(no_char) ? j - last_vhog[no_char] : j + 1;
                i += shift;
                string pp = new string(' ', i) + word;
                Console.WriteLine(words);
                Console.WriteLine(pp);
            }
            return ress_1;
        }
        #endregion
        #region print
        static string print(string word, string words)
        {
            Stopwatch stpwatch = new Stopwatch();
            stpwatch.Start();
            object index_1 = Knut(words, word);
            Console.WriteLine("Индекс по методу Кнута-Мориса-Пратта");
            Console.WriteLine(index_1);
            stpwatch.Stop();
            Console.WriteLine("Время работы: " + stpwatch.Elapsed.TotalMilliseconds.ToString() + " Мс");
            Console.WriteLine("");

            stpwatch.Reset();
            stpwatch.Start();
            object index_2 = Boyer(words, word);
            Console.WriteLine("Индекс по методу Боуэра-Мура");
            Console.WriteLine(index_2);
            Console.WriteLine("Время работы: " + stpwatch.Elapsed.TotalMilliseconds.ToString() + " Мс");
            return "";
        }
        #endregion
        #region Povtor
        static string Povtor(bool n, string words)
        {
            bool flagPovtor = false;
            int num = 0;
            while (!flagPovtor)
            {
                if (!n)
                {
                    num = 1;
                    n = true;
                }
                else
                {
                    Console.WriteLine("\nЕсли хотите найти новое(-ые) слово(-а) нажмите 1" +
                        "\nЕсли не хотите можете хоть что нажать :D");
                    num = int.Parse(Console.ReadLine());
                }
                if (num == 1)
                {
                    string word = Valid("Введите словo для поиска ");

                    if (word.Length > words.Length)
                    {
                        Console.WriteLine("Длинна слова превышает длину текста.\n Слова заменены на слова из текста");
                        string red_f = word;
                        word = words;
                        words = red_f;
                    }
                    print(word, words);
                }
                else
                {
                    flagPovtor = true;
                }
            }
            return "";
        }
        #endregion
        #region Main
        static void Main()
        {

            Console.WriteLine("=== Поиск слова в файле ===");

            bool p = false;

            string filePath = Valid("Введите путь к файлу:");

            string words = ReadFile(filePath);

            if (words == null)
            {
                Console.WriteLine("Не удалось прочитать файл. Программа завершена.");
                Console.ReadKey();
                return;
            }
            Povtor(p, words);
            Console.ReadKey();

        }
        #endregion
    }
}