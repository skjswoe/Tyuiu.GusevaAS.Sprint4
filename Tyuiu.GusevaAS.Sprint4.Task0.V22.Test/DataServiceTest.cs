using Tyuiu.GusevaAS.Sprint4.Task0.V22.Lib;

namespace Tyuiu.GusevaAS.Sprint4.Task0.V22.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int[] array = { 9, 5, 7, 4, 5, 3, 7, 8, 9, 1 };
            int expected = 46;
            int res = ds.GetSumOddArrEl(array);
            Assert.AreEqual(expected, res);
        }
    }
}
