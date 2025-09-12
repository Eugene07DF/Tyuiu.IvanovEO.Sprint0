using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.Ivanov

namespace UnitTestProject1
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckGetMessge()
        {
            var name = "Игорь";
            var res =DataServiceTest.GetMessage(name);
        }
    }
}
