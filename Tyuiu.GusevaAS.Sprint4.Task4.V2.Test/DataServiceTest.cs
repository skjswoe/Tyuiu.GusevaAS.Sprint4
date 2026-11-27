using Tyuiu.GusevaAS.Sprint4.Task4.V2.Lib;


namespace Tyuiu.GusevaAS.Sprint4.Task4.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int[,] mtrx = new int[5, 5] {
                { 2, 2, 5, 5, 9 },
                { 7, 3, 8, 8, 9 },
                { 6, 7, 9, 3, 5 },
                { 7, 5, 7, 7, 8 },
                { 2, 2, 4, 7, 9 }
            };

            int[,] wait = new int[5, 5] {
                { 2, 2, 0, 0, 0 },
                { 0, 0, 8, 8, 0 },
                { 6, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 8 },
                { 2, 2, 4, 0, 0 }
            };

            int[,] res = ds.Calculate(mtrx);

            Assert.AreEqual(wait.GetLength(0), res.GetLength(0));
            Assert.AreEqual(wait.GetLength(1), res.GetLength(1));

            for (int i = 0; i < wait.GetLength(0); i++)
            {
                for (int j = 0; j < wait.GetLength(1); j++)
                {
                    Assert.AreEqual(wait[i, j], res[i, j]);
                }
            }
        }
    }
}
