using Tyuiu.PuzeyichukYA.Sprint2.Task6.V2.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint2.Task6.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidFindMonthSeason()
        {
            DataService ds = new DataService();
            Assert.AreEqual("зима", ds.FindMonthSeason(12));
            Assert.AreEqual("зима", ds.FindMonthSeason(1));
            Assert.AreEqual("весна", ds.FindMonthSeason(4));
            Assert.AreEqual("лето", ds.FindMonthSeason(7));
            Assert.AreEqual("осень", ds.FindMonthSeason(10));
        }
    }
}