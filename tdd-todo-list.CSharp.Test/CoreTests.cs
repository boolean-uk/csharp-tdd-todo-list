using tdd_todo_list.CSharp.Main;
using NUnit.Framework;
using System.Linq;

namespace tdd_todo_list.CSharp.Test
{
    [TestFixture]
    public class CoreTests
    {
        private TodoList todoList;

        [SetUp]
        public void Setup()
        {
            Task.ResetIdCounter();
            todoList = new TodoList();
            todoList.Add("Homework", Priority.High, Category.Work);
            todoList.Add("Laundry", Priority.Medium, Category.Shopping);
            todoList.Add("Shopping", Priority.Low, Category.Shopping);

            var task = todoList.FindByTitle("Homework");
            task.MarkComplete();
        }

        [Test]
        public void GetAll_ReturnsAllTasks()
        {
            var allTasks = todoList.GetAll();
            Assert.AreEqual(3, allTasks.Count);
        }

        [Test]
        public void Add_IncreasesTaskCount()
        {
            int initialCount = todoList.GetAll().Count;
            todoList.Add("Gym", Priority.Medium, Category.Work);
            Assert.AreEqual(initialCount + 1, todoList.GetAll().Count);
        }

        [Test]
        public void Remove_DecreasesTaskCount()
        {
            var taskToRemove = todoList.GetAll()[0];
            bool removed = todoList.Remove(taskToRemove.Id);
            Assert.IsTrue(removed);
            Assert.AreEqual(2, todoList.GetAll().Count);
        }

        [Test]
        public void SortAscending_SortsByTitle()
        {
            var sorted = todoList.SortAscending();
            Assert.AreEqual("Homework", sorted[0].Title);
            Assert.AreEqual("Laundry", sorted[1].Title);
            Assert.AreEqual("Shopping", sorted[2].Title);
        }

        [Test]
        public void SortDescending_SortsByTitle()
        {
            var sorted = todoList.SortDescending();
            Assert.AreEqual("Shopping", sorted[0].Title);
            Assert.AreEqual("Laundry", sorted[1].Title);
            Assert.AreEqual("Homework", sorted[2].Title);
        }

        [Test]
        public void FindByTitle_ReturnsCorrectTask()
        {
            var task = todoList.FindByTitle("Laundry");
            Assert.IsNotNull(task);
            Assert.AreEqual("Laundry", task.Title);
        }

        [Test]
        public void FindByTitle_TaskNotFoundReturnsNull()
        {
            var task = todoList.FindByTitle("NonExisting");
            Assert.IsNull(task);
        }

        [Test]
        public void GetCompleted_ReturnsOnlyCompletedTasks()
        {
            var completed = todoList.GetCompleted();
            Assert.AreEqual(1, completed.Count);
            Assert.AreEqual("Homework", completed[0].Title);
        }

        [Test]
        public void GetInComplete_ReturnsOnlyIncompleteTasks()
        {
            var incomplete = todoList.GetInComplete();
            Assert.AreEqual(2, incomplete.Count);
            var titles = incomplete.Select(t => t.Title).ToList();
            CollectionAssert.AreEquivalent(new[] { "Laundry", "Shopping" }, titles);
        }

        [Test]
        public void ListByPriority_ReturnsTasksOfThatPriority()
        {
            var highPriority = todoList.ListByPriority(Priority.High);
            Assert.AreEqual(1, highPriority.Count);
            Assert.AreEqual("Homework", highPriority[0].Title);

            var mediumPriority = todoList.ListByPriority(Priority.Medium);
            Assert.AreEqual(1, mediumPriority.Count);
            Assert.AreEqual("Laundry", mediumPriority[0].Title);
        }

         [Test]
        public void FindById_ReturnsCorrectTask()
        {
            var task = todoList.FindById(2);
            Assert.IsNotNull(task);
            Assert.AreEqual("Laundry", task.Title);
        }

        [Test]
        public void UpdateTitle_ChangesTitleSuccessfully()
        {
            bool updated = todoList.UpdateTitle(2, "Wash Laundry");
            var task = todoList.FindById(2);
            Assert.IsTrue(updated);
            Assert.AreEqual("Wash Laundry", task.Title);
        }

        [Test]
        public void ChangeStatus_UpdatesTaskStatus()
        {
            bool changed = todoList.ChangeStatus(2, TaskStatus.Complete);
            var task = todoList.FindById(2);
            Assert.IsTrue(changed);
            Assert.AreEqual(TaskStatus.Complete, task.Status);
        }

        [Test]
        public void ListByCategory_ReturnsTasksInCategory()
        {
            var shoppingTasks = todoList.ListByCategory(Category.Shopping);
            Assert.AreEqual(2, shoppingTasks.Count);
            CollectionAssert.AreEquivalent(new[] { "Laundry", "Shopping" }, shoppingTasks.Select(t => t.Title));
        }

        [Test]
        public void LongestTask_ReturnsTaskWithMaxDuration()
        {
            // Adjust CompletedAt for more tasks
            var shoppingTask = todoList.FindByTitle("Laundry");
            shoppingTask.MarkComplete();
            shoppingTask.CompletedAt = shoppingTask.CreatedAt.AddDays(7);

            var longest = todoList.LongestTask();
            Assert.AreEqual("Laundry", longest.Title);
        }

        [Test]
        public void ShortestTask_ReturnsTaskWithMinDuration()
        {
            var shoppingTask = todoList.FindByTitle("Laundry");
            shoppingTask.MarkComplete();
            shoppingTask.CompletedAt = shoppingTask.CreatedAt.AddDays(7);

            var homeworkTask = todoList.FindByTitle("Homework");
            var shortest = todoList.ShortestTask();
            Assert.AreEqual("Homework", shortest.Title);
        }

        [Test]
        public void TasksLongerThan_ReturnsTasksExceedingDuration()
        {
            var homeworkTask = todoList.FindByTitle("Homework");
            var shoppingTask = todoList.FindByTitle("Laundry");
            shoppingTask.MarkComplete();
            shoppingTask.CompletedAt = shoppingTask.CreatedAt.AddDays(7);

            TimeSpan duration = TimeSpan.FromDays(6);
            var longTasks = todoList.TasksLongerThan(duration);
            Assert.AreEqual(1, longTasks.Count);
            Assert.AreEqual("Laundry", longTasks[0].Title);
        }
    }
}

