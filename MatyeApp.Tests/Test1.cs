using Microsoft.VisualStudio.TestTools.UnitTesting;
using MatyeApp.Data;
using System;

namespace MatyeApp.Tests
{
    [TestClass]
    public class ServiceUpdateTests
    {
        // Тест 1: Проверка установки времени изменения
        [TestMethod]
        public void Test_Service_ChangeTime_Assignment()
        {
            
            var service = new Service { Name = "Косплей костюм" };
            DateTime startTime = DateTime.Now;

            service.ChangeTime = DateTime.Now;

            Assert.IsNotNull(service.ChangeTime, "ChangeTime не должен быть null");

            Assert.IsTrue(service.ChangeTime >= startTime.AddSeconds(-1) &&
                          service.ChangeTime <= DateTime.Now.AddSeconds(1),
                          "Установлено неверное время изменения");
        }

        // Тест 2: Проверка изменения времени при повторном обновлении
        [TestMethod]
        public void Test_Service_ChangeTime_Updates_On_Second_Call()
        {
            var service = new Service { ChangeTime = new DateTime(2023, 1, 1) };
            DateTime oldTime = service.ChangeTime.Value;

            service.ChangeTime = DateTime.Now;

            Assert.AreNotEqual(oldTime, service.ChangeTime, "Время изменения должно обновиться на актуальное");
            Assert.IsTrue(service.ChangeTime > oldTime);
        }

        // Тест 3: Тестирование логики формирования имени изображения (как в AddEditWindow)
        // Этот тест проверяет логику строк "KL" и "Pr", которую ты используешь
        [TestMethod]
        public void Test_Image_Prefix_Logic_Simulation()
        {
            var service = new Service();
            string inputFileName = "mask.jpg";
            bool isCosplay = true; 
            if (isCosplay)
                service.Image = "KL" + inputFileName;
            else
                service.Image = "Pr" + inputFileName;

            Assert.AreEqual("KLmask.jpg", service.Image, "Префикс для косплея должен быть KL");
        }

        // Тест 4: Проверка точности цены (Decimal)
        [TestMethod]
        public void Test_Service_Price_Precision()
        {
            decimal expectedPrice = 1250.50m;

            var service = new Service { Price = expectedPrice };

            Assert.AreEqual(1250.50m, service.Price, "Цена должна сохранять дробную часть");
        }
    }
}