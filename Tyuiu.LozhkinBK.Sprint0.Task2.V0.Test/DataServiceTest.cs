using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.LozhkinBK.Sprint0.Task2.V0.Lib;

namespace Tyuiu.LozhkinBK.Sprint0.Task2.V0.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckGetMessageValid()
        {
            // Область создания методов тестирования, методов из библиотеки
            var name = "Богдан";
            var res = DataService.GetMessage(name);

            //Вызовем класс Assert и метод AreEqual
            Assert.AreEqual("Привет..., Богдан", res);
        }
    }

}
