using github_zadacha;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using github_zadacha;

namespace TodoManager_Test
{
    [TestFixture]
    public class TodoManagerTests
    {


        [SetUp]
        public void SetUp()
        {

        }

        [Test]
        public void Test()
        {
            Assert.Pass();
        }

        [TestCase(-1, true, true)]
        [TestCase(-1, false, false)]
        [TestCase(-1, false, false)]
        [TestCase(-1, true, true)]
        [TestCase(-1, false, false)]
        [TestCase(-1, true, true)]


        [Test]
        public void Deserialize_WithDifferentDueDates_PreservesCompilationStatus(

            int dayFromToday,
            bool savedStatus,
            bool expectedStatus
            )
        {

            DateTime dueDate = DateTime.Today.AddDays(dayFromToday);

            string json = JsonSerializer.Serialize(new
            {
                Id = 1,
                Title = "Uchebna zadacha",
                Description = "Podgotovka za kontrolno",
                DueDate = dueDate,
                IsCompleted = savedStatus
            });

            TodoItem? todo = JsonSerializer.Deserialize<TodoItem>(json);

            Assert.That(todo,Is.Not.Null);
            Assert.That(todo!.IsCompleted, Is.EqualTo(expectedStatus));
            Assert.That(todo.DueDate, Is.EqualTo(dueDate));
        }
    }
}
