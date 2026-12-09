using Tyuiu.SviridkinGV.Sprint4.Task5.V30.Lib;

namespace Tyuiu.SviridkinGV.Sprint4.Task5.V30.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[5, 5]
            {
                { -2,  1,  0,  4, -1 },
                {  3, -2,  2,  0,  1 },
                { -1,  4, -2,  3,  0 },
                {  2,  0,  1, -1,  4 },
                { -2,  3,  0,  2, -1 }
            };

            int res = ds.Calculate(matrix);
            int wait = 30;

            Assert.AreEqual(wait, res);
        }
    }
}