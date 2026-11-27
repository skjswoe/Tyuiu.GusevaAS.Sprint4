using Tyuiu.GusevaAS.Sprint4.Task5.V20.Lib;

namespace Tyuiu.GusevaAS.Sprint4.Task5.V20.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            int[,] mtrx = new int[5, 5] {
                { 1, -2, 3, -4, 5 },
                { -1, 2, -3, 4, -5 },
                { 0, 0, 0, 0, 0 },
                { 1, 2, 3, 4, 5 },
                { -7, -7, -7, -7, -7 }
            };

            int wait = 30;
            int res = ds.Calculate(mtrx);
            Assert.AreEqual(wait, res);
        }
    }
}
