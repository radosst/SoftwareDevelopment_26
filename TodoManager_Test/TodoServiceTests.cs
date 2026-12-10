using github_zadacha;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoManager_Test
{
    [TestFixture]
    internal class TodoServiceTests
    {
        private string filePath;

        private TodoService service;

        [SetUp]
        public void Setup()
        {
            filePath = "test-todo.json";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            FileStorage repo = new FileStorage(filePath);
            service = new TodoService(repo);
        }

        //vurshi sushtata rabota kato Set Upa gore no ponqkoga ne stava sus Set up i izpolzvame Tear Down
        //[TearDown]
        //public void TearDown()
        //{
        //    if(File.Exists(filePath))
        //    {
        //        File.Delete(filePath);
        //    }
        //}

        [Test]
        public void Add_WhenDataValid_AddTodos()
        {
            //Add
            service.Add("1 задача", "математика", DateTime.Today.AddDays(1));
            service.Add("2 задача", "БЕЛ", DateTime.Today.AddDays(1));


            var todos =service.GetAll();

            Assert.That(todos.Count, Is.EqualTo(2));
            Assert.That(todos[0].Title, Is.EqualTo("1 задача"));
            Assert.That(todos[0].Id, Is.EqualTo(1));
            
        }
    }

}
