using Tyuiu.GusevaAS.Sprint4.Task6.V11.Lib;

namespace Tyuiu.GusevaAS.Sprint4.Task6.V11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #4 | Выполнила: Гусева А. С. | РППб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Класс Array                                                       *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #11                                                             *");
            Console.WriteLine("* Выполнила: Гусева Алиса Степановна | РППб-26-1                          *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан строковый массив данных [\"Кошка\", \"Собака\", \"Слон\",           *");
            Console.WriteLine("* \"Жираф\", \"Бегемот\", \"Игуана\", \"Ягуар\"] используя класс          *");
            Console.WriteLine("* Array подсчитайте количество элементов, длина которых равна 5.          *");
            Console.WriteLine("***************************************************************************");

            string[] week = new string[] { "Кошка", "Собака", "Слон", "Жираф", "Бегемот", "Игуана", "Ягуар" };

            Console.WriteLine("Исходный массив:");
            for (int i = 0; i <= week.Length - 1; i++)
            {
                Console.WriteLine(week[i]);
            }

            Console.WriteLine();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            int nums = ds.Calculate(week);
            Console.WriteLine("Количество элементов, длина которых = 5: " + nums);
            Console.ReadLine();
        }
    }
}
