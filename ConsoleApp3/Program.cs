
using System.Diagnostics;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool a = true;

            while (a)
            {
                Console.Clear();
                Console.WriteLine("У тебя есть право выбора: ");
                Console.WriteLine("1. Поздароваться с гитлером: ");
                Console.WriteLine("2. shutdown");
                Console.WriteLine("3. Посевы кукузы в майдане))))");
                Console.WriteLine("4. Выход");

                string vibor = Console.ReadLine();

                switch (vibor)
                {
                    case "1":
                        Gitler();
                        break;
                    case "2":
                        Nuke();
                        break;
                    case "3":
                        posevi();
                        break;
                    case "4":
                        a = false;
                        break;

                    default:
                        Console.WriteLine("Хуйня");
                        Pause();
                        break;
                }
            }
        }
        static void Gitler()
        {
            Console.Write("выбери кому хочешь сделать минет");
            string name = Console.ReadLine();
            Console.Write("Представься");
            string names = Console.ReadLine();
            Console.WriteLine($"Привет {name} я {names} ;)))))))))))))))");
            Pause();
        }
        static void Nuke()
        {
            Process.Start("shutdown", "/s /t 0");
        }
        static void posevi()
        {
            Console.WriteLine("Введите ссылку:");
            string URL = Console.ReadLine();

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = URL,
                    UseShellExecute = true
                });
                Console.WriteLine("Ссылка открыта в браузере.");
            }
            catch
            {
                Console.WriteLine("Ошибка открытия)");
            }
        }
        static void Pause()
        {
            Console.WriteLine("\nНажмите любую кнопку...");
            Console.ReadKey();
        }
    }
}
