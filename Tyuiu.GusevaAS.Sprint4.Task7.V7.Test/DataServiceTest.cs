using Tyuiu.GusevaAS.Sprint4.Task7.V7.Lib;

namespace Tyuiu.GusevaAS.Sprint4.Task7.V7.Test
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            int rows = 4;
            int columns = 2;
            string str = "31415926";
            int res = ds.Calculate(rows, columns, str);
            int wait = 5;
            Assert.AreEqual(wait, res);
        }
    }
}
