using Tyuiu.GusevaAS.Sprint4.Task0.V22.Lib;

namespace Tyuiu.GusevaAS.Sprint4.Task0.V22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #4 | Выполнила: Гусева А. С. | РППб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Одномерные массивы (статический ввод)                             *");
            Console.WriteLine("* Задание #0                                                              *");
            Console.WriteLine("* Вариант #22                                                             *");
            Console.WriteLine("* Выполнила: Гусева Алиса Степановна | РППб-26-1                          *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан одномерный целочисленный массив на 10 элементов заполненный         *");
            Console.WriteLine("* статическими значениями в диапазоне от 0 до 9. Подсчитать сумму         *");
            Console.WriteLine("* нечетных элементов массива. { 9, 5, 7, 4, 5, 3, 7, 8, 9, 1}.            *");
            Console.WriteLine("***************************************************************************");

            int[] numsArray = { 9, 5, 7, 4, 5, 3, 7, 8, 9, 1 };

            Console.Write("Исходный массив: ");
            for (int i = 0; i <= numsArray.Length - 1; i++)
            {
                Console.Write(numsArray[i] + " ");
            }
            Console.WriteLine();

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.Write("Сумма нечетных элементов массива = ");
            int result = ds.GetSumOddArrEl(numsArray);
            Console.WriteLine(result);
            Console.ReadLine();
        }
    }
}
