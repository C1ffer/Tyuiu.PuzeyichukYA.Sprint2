using Tyuiu.PuzeyichukYA.Sprint2.Task5.V6.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint2.Task5.V6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнил: Пузейчук Я. А. | ПИНб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Оператор switch                                                   *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #6                                                              *");
            Console.WriteLine("* Выполнил: Пузейчук Ян Александрович | ПИНб-26-1                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Масти игральных карт: пики - 1, трефы - 2, бубны - 3, червы - 4.        *");
            Console.WriteLine("* Достоинства: валет - 11, дама - 12, король - 13, туз - 14 (шестерка -   *");
            Console.WriteLine("* 6, семерка - 7 и т. п.). По номеру масти m (1 <= m <= 4) и номеру       *");
            Console.WriteLine("* достоинства k (6 <= k <= 14) определить полное название карты в         *");
            Console.WriteLine("* виде «Дама пик», «Шестерка бубен» и т. п. с помощью оператора switch.   *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ВХОДНЫЕ ДАННЫЕ:                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Масть m: 1 - пики, 2 - трефы, 3 - бубны, 4 - червы                      *");
            Console.WriteLine("* Достоинство k: от 6 до 14                                               *");

            Console.WriteLine("Введите номер масти m:");
            int m = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите номер достоинства k:");
            int k = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(ds.FindCardNameAndValue(m, k));

            Console.ReadLine();
        }
    }
}