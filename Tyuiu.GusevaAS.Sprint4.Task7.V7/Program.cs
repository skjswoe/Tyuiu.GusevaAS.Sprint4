using Tyuiu.GusevaAS.Sprint4.Task7.V7.Lib;

namespace Tyuiu.GusevaAS.Sprint4.Task7.V7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #4 | Выполнила: Гусева А. С. | РППб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #7                                                              *");
            Console.WriteLine("* Выполнила: Гусева Алиса Степановна | РППб-26-1                          *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дана строка из одноразрядных цифр \"31415926\".                         *");
            Console.WriteLine("* Преобразуйте ее в матрицу 4 на 2 и подсчитайте количество нечетных      *");
            Console.WriteLine("* чисел в матрице.                                                        *");
            Console.WriteLine("***************************************************************************");

            int rows = 4;     
            int columns = 2;
            string str = "31415926";

            Console.WriteLine($"Строка: {str}");
            Console.WriteLine($"Размер матрицы: {rows} на {columns}");

            Console.WriteLine();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            int res = ds.Calculate(rows, columns, str);

            Console.WriteLine("Количество нечетных чисел = " + res);
            Console.ReadLine();
        }
    }
}
