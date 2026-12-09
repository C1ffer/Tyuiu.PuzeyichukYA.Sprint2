using Tyuiu.PuzeyichukYA.Sprint2.Task4.V10.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint2.Task4.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculateThen()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(1, 9);
            double wait = 1.037;
            Assert.AreEqual(wait, res);
        }

        [TestMethod]
        public void ValidCalculateElse()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(2, 3);
            double wait = 20.5;
            Assert.AreEqual(wait, res);
        }
    }
}