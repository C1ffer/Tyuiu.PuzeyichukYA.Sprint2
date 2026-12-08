using Tyuiu.PuzeyichukYA.Sprint2.Task1.V16.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint2.Task1.V16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнил: Пузейчук Я. А. | ПИНб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Логические операции                                               *");
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #16                                                             *");
            Console.WriteLine("* Выполнил: Пузейчук Ян Александрович | ПИНб-26-1                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу из операций сравнений (==, !=, <, >, <=, >=,         *");
            Console.WriteLine("* последовательность можно чередовать, но использовать один раз в         *");
            Console.WriteLine("* выражении) и логических операций (|, &, ||, &&, !, ^,                   *");
            Console.WriteLine("* последовательность операций не должна нарушаться), а также              *");
            Console.WriteLine("* арифметических выражений, которая вернет логическую                     *");
            Console.WriteLine("* последовательность (массив): (True, True, True, False, True, False),    *");
            Console.WriteLine("* при a = 145, b = 716, c = 144, d = 137                                  *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ВХОДНЫЕ ДАННЫЕ:                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* a = 145                                                                 *");
            Console.WriteLine("* b = 716                                                                 *");
            Console.WriteLine("* c = 144                                                                 *");
            Console.WriteLine("* d = 137                                                                 *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            int a = 145;
            int b = 716;
            int c = 144;
            int d = 137;
            bool[] res = ds.GetLogicalOperations(a, b, c, d);
            Console.WriteLine(string.Join(", ", res));

            Console.ReadLine();
        }
    }
}