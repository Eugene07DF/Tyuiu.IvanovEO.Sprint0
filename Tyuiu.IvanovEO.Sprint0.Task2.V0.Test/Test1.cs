using Tyuiu.IvanovEO.Sprint0.Task2.V0.Lib;
namespace Tyuiu.IvanovEO.Sprint0.Task2.V0.Test
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void CheckGetMessge()
        {
            var name = "Игорь";
            var res =DataServiceTest.GetMessage(name);
            Assert.AreEqual("Привет , Игорь", res);

        }
    }
}
