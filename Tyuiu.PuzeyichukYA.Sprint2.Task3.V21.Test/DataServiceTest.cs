using Tyuiu.PuzeyichukYA.Sprint2.Task3.V21.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint2.Task3.V21.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            Assert.AreEqual(648.0, ds.Calculate(3));
            Assert.AreEqual(0.833, ds.Calculate(0));
            Assert.AreEqual(2.0, ds.Calculate(1));
            Assert.AreEqual(0.64, ds.Calculate(-2));
            Assert.AreEqual(-285.962, ds.Calculate(-26));
        }
    }
}