
namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                //Простой калькулятор
                Console.WriteLine("Простой калькулятор");

                Console.Write("Введите первое число: ");
                double a = Convert.ToDouble(Console.ReadLine());

                Console.Write("Введите второе число: ");
                double b = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Выберите операцию ( +, -, *, /); ");
                string op = Console.ReadLine();

                double result = 0;
                switch (op)
                {
                    case "+":
                        result = a + b;
                        break;
                    case "-":
                        result = a - b;
                        break;
                    case "*":
                        result = a * b;
                        break;
                    case "/":
                        if (b != 0)
                            result = a / b;
                        else
                        {
                            Console.WriteLine("Хуй тебе а не деление на ноль,пидарас блять конченый");
                            return;
                        }
                        break;
                    default:
                        Console.WriteLine("Неизвесная хуйня");
                        return;
                }
                Console.WriteLine("Результат: " + result);
                Console.ReadKey();
            }
        }
    }
}
