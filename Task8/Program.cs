using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task8
{
    public enum Status
    {
        Warning, Info, Error
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            bool iswork = true;
            bool isstarted = true;
            bool iscreated = false;
            while (iswork)
            {
                string Path = "text.txt";
                    StreamWriter sw = new StreamWriter(Path, true);
                if (isstarted)
                {
                    sw.WriteLine($"{Status.Info}: Программа запущена в {DateTime.Now}");
                    isstarted = false;
                }
                Console.WriteLine("Выберете действие");
                string a = Console.ReadLine();
                switch (a)
                {
                    case "1":
                        sw.Dispose();
                        StreamReader sr = new StreamReader(Path);
                        Console.WriteLine(sr.ReadToEnd());
                        sr.Dispose();
                        break;
                    case "2":
                        sw.Dispose();
                        StreamWriter sw2 = new StreamWriter(Path);
                        sw2.Dispose();
                        break;
                    case "3":
                        Console.WriteLine("Введите текст для записи");
                        string c = Console.ReadLine();
                        sw.WriteLine( $"{Status.Info}: Добавлен текст в {DateTime.Now}: {c}");
                        sw.Dispose();
                        break;
                    case "4":
                        iswork = false;
                        sw.Dispose();
                        return;
                    case "5":
                        sw.Dispose();
                        Console.WriteLine("Введите сколько строк вы хотите прочитать");
                        int df = int.Parse(Console.ReadLine());
                        StreamReader sr3 = new StreamReader(Path);
                        List<string> outputStrings = new List<string>();
                        while (!sr3.EndOfStream)
                        {
                            outputStrings.Add(sr3.ReadLine());
                        }
                        
                        for (int i = (outputStrings.Count - df); i < outputStrings.Count; i++)
                        {
                            Console.WriteLine(outputStrings[i]);
                        }

                        sr3.Dispose();
                        break;
                }
                sw.Dispose();
            }
            
        }
    }
}
