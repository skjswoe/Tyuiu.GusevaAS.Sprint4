using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.GusevaAS.Sprint4.Task6.V11.Lib
{
    public class DataService : ISprint4Task6V11
    {
        public int Calculate(string[] array)
        {
            string[] mas = Array.FindAll(array, word => word.Length == 5);
            return mas.Length;
        }
    }
}
