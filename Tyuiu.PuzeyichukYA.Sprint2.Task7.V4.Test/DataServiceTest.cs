using Tyuiu.PuzeyichukYA.Sprint2.Task7.V4.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint2.Task7.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCheckDotInShadedArea()
        {
            DataService ds = new DataService();
            Assert.IsTrue(ds.CheckDotInShadedArea(0.5, 0.5));
            Assert.IsTrue(ds.CheckDotInShadedArea(-0.1, 0.1));
            Assert.IsTrue(ds.CheckDotInShadedArea(-0.9, 0.1));
        }

        [TestMethod]
        public void ValidCheckDotOutOfShadedArea()
        {
            DataService ds = new DataService();
            Assert.IsFalse(ds.CheckDotInShadedArea(0.1, 0.1));
            Assert.IsFalse(ds.CheckDotInShadedArea(0, -0.5));
            Assert.IsFalse(ds.CheckDotInShadedArea(1, 1));
        }
    }
}