using Tyuiu.GusevaAS.Sprint4.Task1.V6.Lib;

namespace Tyuiu.GusevaAS.Sprint4.Task1.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            int[] numsArray = { 2, 4, 4, 7, 2, 5, 4, 3, 3, 4 };
            int wait = 1024;
            int res = ds.Calculate(numsArray);
            Assert.AreEqual(wait, res);
        }
    }
}
