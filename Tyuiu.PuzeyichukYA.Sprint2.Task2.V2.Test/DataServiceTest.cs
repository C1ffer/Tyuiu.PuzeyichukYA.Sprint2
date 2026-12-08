
using Tyuiu.PuzeyichukYA.Sprint2.Task2.V2.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint2.Task2.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCheckDotInShadedArea()
        {
            DataService ds = new DataService();
            Assert.IsTrue(ds.CheckDotInShadedArea(9, 5));
            Assert.IsTrue(ds.CheckDotInShadedArea(4, 12));
            Assert.IsTrue(ds.CheckDotInShadedArea(13, 8));
        }

        [TestMethod]
        public void ValidCheckDotOutOfShadedArea()
        {
            DataService ds = new DataService();
            Assert.IsFalse(ds.CheckDotInShadedArea(1, 1));
            Assert.IsFalse(ds.CheckDotInShadedArea(11, 3));
            Assert.IsFalse(ds.CheckDotInShadedArea(5, 7));
        }
    }
}