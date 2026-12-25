using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data;

namespace UnitTestProjectMikhailinIU
{
    [TestClass]
    public class UnitTestMikhailinIU
    {
        private TestContext testContextInstance;

        // Свойство TestContext обязательно для управляемых данными тестов
        public TestContext TestContext
        {
            get { return testContextInstance; }
            set { testContextInstance = value; }
        }

        [TestMethod]
        [DeploymentItem("TestData_MikhailinIU.xml")] // Гарантирует копирование файла в папку запуска теста
        [DataSource("MyXmlDataSource_MikhailinIU")]   // Ссылается на имя источника в App.config
        public void Add_ShouldReturnCorrectSum_MikhailinIU()
        {
            // 1. Подготовка (Arrange): получение данных из текущей строки XML
            int input1 = Convert.ToInt32(TestContext.DataRow["Input1"]);
            int input2 = Convert.ToInt32(TestContext.DataRow["Input2"]);
            int expected = Convert.ToInt32(TestContext.DataRow["ExpectedSum"]);

            Calculator_MikhailinIU calc = new Calculator_MikhailinIU();

            // 2. Выполнение (Act)
            int actual = calc.Add(input1, input2);

            // 3. Проверка (Assert): проверяемое утверждение
            Assert.AreEqual(expected, actual, $"Ошибка: сумма {input1} и {input2} должна быть равна {expected}, но получено {actual}");
        }
    }

    // Тестируемый класс (можно вынести в отдельный файл проекта)
    public class Calculator_MikhailinIU
    {
        public int Add(int a, int b)
        {
            return a + b;
        }
    }
}
