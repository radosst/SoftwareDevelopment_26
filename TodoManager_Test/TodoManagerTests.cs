using github_zadacha;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace TodoManager_Test
{
    [TestFixture]
    public class TodoManagerTests
    {
        private TodoItem todo;

        [SetUp]
        public void SetUp()
        {
            todo = new TodoItem(1, "Учебна задача","", DateTime.Today);
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase("A")]
        [TestCase(" A ")]
        [TestCase("Ab")]

        public void Title_WhenInvalid_ThrowArgumentException(string title)
        {
            Assert.Throws<ArgumentException>(() => todo.Title = title);
        }

        [TestCase(-1)]
        [TestCase(0)]
        [TestCase(-10)]
      
        public void Id_WhenInvalid_ThrowArgumentException(int id)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () =>
            {
                new TodoItem(id, "Учебна задача", "", DateTime.Today);
            }
            );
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
