using Tyuiu.PuzeyichukYA.Sprint2.Task5.V6.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint2.Task5.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidFindCardNameAndValue()
        {
            DataService ds = new DataService();
            Assert.AreEqual("Дама треф", ds.FindCardNameAndValue(2, 12));
            Assert.AreEqual("Шестерка бубен", ds.FindCardNameAndValue(3, 6));
            Assert.AreEqual("Туз пик", ds.FindCardNameAndValue(1, 14));
            Assert.AreEqual("Король червей", ds.FindCardNameAndValue(4, 13));
        }
    }
}