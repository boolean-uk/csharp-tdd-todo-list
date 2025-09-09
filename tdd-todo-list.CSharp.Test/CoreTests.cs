using NUnit.Framework;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using tdd_todo_list.CSharp.Main;
using Task = tdd_todo_list.CSharp.Main.Task;

namespace tdd_todo_list.CSharp.Test
{
    [TestFixture]
    public class CoreTests
    {

        [Test]
        public void FirstTest()
        {
            TodoList core = new TodoList();
            Assert.Pass();
        }
        #region Core tests
        [Test]
        public void AddTaskTest()
        {
            TodoList core = new TodoList();
            Task task = new Task("test", "work", 1, false, DateTime.Now);
            bool result = core.AddTask(task);
            bool expectedResult = true;
            Assert.That(result == expectedResult);
        }

        [Test]
        public void DisplayTasksTest()
        {
            TodoList core = new TodoList();
            Task task1 = new Task("laundry", "chores", 1, false, DateTime.Now);
            Task task2 = new Task("dishes", "chores", 1, false, DateTime.Now);
            Task task3 = new Task("floor wash", "chores", 1, false, DateTime.Now);
            core.AddTask(task1);
            core.AddTask(task2);
            core.AddTask(task3);
            List<Task> allTasks = core.DisplayTasks();
            Assert.That(task1 == allTasks[0]);
            Assert.That(task2 == allTasks[1]);
            Assert.That(task3 == allTasks[2]);
        }

        [Test]

        public void ChangeStatusOfTaskTest()
        {
            Task t1 = new Task("laundry", "chores", 1, false, DateTime.Now);
            bool expectedResult = true;
            t1.ChangeStatus();
            Assert.That(t1._complete == expectedResult);

        }

        [Test]
        public void FilterCompleteTasksTest()
        {
            TodoList core = new TodoList();
            Task t1 = new Task("laundry", "chores", 1, true, DateTime.Now);
            Task t2 = new Task("Vacuum", "chores", 1, false, DateTime.Now);
            Task t3 = new Task("dishes", "chores", 1, true, DateTime.Now);
            Task t4 = new Task("dust", "chores", 1, false, DateTime.Now);
            Task t5 = new Task("cook", "chores", 1, true, DateTime.Now);
            core.AddTask(t1);
            core.AddTask(t2);
            core.AddTask(t3);
            core.AddTask(t4);
            core.AddTask(t5);
            List<Task> expectedResult = [t1, t3, t5];
            List<Task> result = core.GetTaskByStatus("c");
            Assert.That(result,Is.EqualTo(expectedResult));
        }

        [Test]
        public void FilterIncompleteTasksTest()
        {
            TodoList core = new TodoList();
            Task t1 = new Task("laundry", "chores", 1, true, DateTime.Now);
            Task t2 = new Task("Vacuum", "chores", 1, false, DateTime.Now);
            Task t3 = new Task("dishes", "chores", 1, true, DateTime.Now);
            Task t4 = new Task("dust", "chores", 1, false, DateTime.Now);
            Task t5 = new Task("cook", "chores", 1, true, DateTime.Now);
            core.AddTask(t1);
            core.AddTask(t2);
            core.AddTask(t3);
            core.AddTask(t4);
            core.AddTask(t5);
            List<Task> expectedResult = [t2, t4];
            List<Task> result = core.GetTaskByStatus("i");
            Assert.That(result, Is.EqualTo(expectedResult));
        }


        [Test]
        public void DisplayTasksTestAscending()
        {
            TodoList core = new TodoList();
            Task task1 = new Task("laundry", "chores", 1, false, DateTime.Now);
            Task task2 = new Task("dishes", "chores", 1, false, DateTime.Now);
            Task task3 = new Task("floor wash", "chores", 1, false, DateTime.Now);
            core.AddTask(task1);
            core.AddTask(task2);
            core.AddTask(task3);
            List<Task> allTasks = core.DisplayTasks("a");
            Assert.That(task1 == allTasks[2]);
            Assert.That(task2 == allTasks[0]);
            Assert.That(task3 == allTasks[1]);

        }

        [Test]
        public void DisplayTasksTestDescending()
        {
            TodoList core = new TodoList();
            Task task1 = new Task("laundry", "chores", 1, false, DateTime.Now);
            Task task2 = new Task("dishes", "chores", 1, false, DateTime.Now);
            Task task3 = new Task("floor wash", "chores", 1, false, DateTime.Now);
            core.AddTask(task1);
            core.AddTask(task2);
            core.AddTask(task3);
            List<Task> allTasks = core.DisplayTasks("d");
            Assert.That(task1 == allTasks[0]);
            Assert.That(task2 == allTasks[2]);
            Assert.That(task3 == allTasks[1]);

        }

        [Test]
        public void GetTaskTestName()
        {
            TodoList core = new TodoList();
            Task task = new Task("test", "work", 1, false, DateTime.Now);
            core.AddTask(task);
            string result = core.GetTask("laundry");
            string expectedResult = "Task not found";
            Assert.That(result == expectedResult);
        }

        [Test]
        public void RemoveTasksTest()
        {
            TodoList core = new TodoList();
            Task task1 = new Task("laundry", "chores", 1, false, DateTime.Now);
            Task task2 = new Task("dishes", "chores", 1, false, DateTime.Now);
            Task task3 = new Task("floor wash", "chores", 1, false, DateTime.Now);
            core.AddTask(task1);
            core.AddTask(task2);
            core.AddTask(task3);
            Assert.That(core.GetTask("laundry") == "Task found");
            core.RemoveTask("laundry");
            string result = core.GetTask("laundry");
            string expectedResult = "Task not found";
            Assert.That(result == expectedResult);
        }

        [Test]
        public void ListTaskByPriority()
        {
            TodoList core = new TodoList();
            Task t1 = new Task("laundry", "chores", 1, true, DateTime.Now);
            Task t2 = new Task("Vacuum", "chores", 2, false, DateTime.Now);
            Task t3 = new Task("dishes", "chores", 3, true, DateTime.Now);
            Task t4 = new Task("dust", "chores", 1, false, DateTime.Now);
            Task t5 = new Task("cook", "chores", 3, true, DateTime.Now);
            core.AddTask(t1);
            core.AddTask(t2);
            core.AddTask(t3);
            core.AddTask(t4);
            core.AddTask(t5);
            List<Task> expectedResult = [t1, t4, t2, t3, t5];
            List<Task> result = core.ListByPriority();
            Assert.That(result, Is.EqualTo(expectedResult));
        }

        #endregion


        #region Extension 
        [Test]
        public void GetTaskTestId()
        {
            TodoList core = new TodoList();
            Task task = new Task("test", "work", 1, false, DateTime.Now);
            core.AddTask(task);
            Task result = core.GetTask(1);
            Assert.That(result == task);
        }

        [Test]
        public void ChangeNameByIdTest()
        {
            TodoList core = new TodoList();
            Task task = new Task("laundry", "chore", 1, false, DateTime.Now);
            core.AddTask(task);
            core.ChangeName(1, "vacuum");
            string result = "vacuum";
            Assert.That(task._name == result);
        }

        [Test]
        public void ChangeStatusByIdTest()
        {
            TodoList core = new TodoList();
            Task task = new Task("laundry", "chore", 1, false, DateTime.Now);
            core.AddTask(task);
            core.ChangeStatus(1);
            Assert.That(task._complete == true);
        }

        [Test]
        public void TaskCreationTimeTest()
        {
            TodoList core = new TodoList();
            DateTime now = DateTime.Now;
            Task task = new Task("laundry", "chore", 1, false, now);
            core.AddTask(task);
            DateTime created = core.GetTask(1)._created;
            Assert.That(created, Is.EqualTo(now));
        }

        [Test]
        public void TaskCompletionTimeTest()
        {
            TodoList core = new TodoList();
            DateTime now = DateTime.Now;
            Task task = new Task("laundry", "chore", 1, false, now);
            core.AddTask(task);
            core.ChangeStatus(1);
            DateTime? finished = core.GetTask(1)._finished;
            Assert.That(finished > core.GetTask(1)._created);
        }

        [Test]
        public void LongestTimeToCompleteTest()
        {
            TodoList core = new TodoList();
            DateTime now = DateTime.Now;
            Task t1 = new Task("laundry", "chores", 1, false, now);
            Task t2 = new Task("Vacuum", "chores", 2, false, now);
            Task t3 = new Task("dishes", "chores", 3, false, now);
            Task t4 = new Task("dust", "chores", 1, false, now);
            Task t5 = new Task("cook", "chores", 3, false, now);
            core.AddTask(t1);
            core.AddTask(t2);
            core.AddTask(t3);
            core.AddTask(t4);
            core.AddTask(t5);
            foreach (int key in core.tasks.Keys) core.ChangeStatus(key);
            Assert.That(core.GetLongestTask() == t5);

        }

        [Test]
        public void ShortestTimeToCompleteTest()
        {
            TodoList core = new TodoList();
            DateTime now = DateTime.Now;
            Task t1 = new Task("laundry", "chores", 1, false, now);
            Task t2 = new Task("Vacuum", "chores", 2, false, now);
            Task t3 = new Task("dishes", "chores", 3, false, now);
            Task t4 = new Task("dust", "chores", 1, false, now);
            Task t5 = new Task("cook", "chores", 3, false, now);
            core.AddTask(t1);
            core.AddTask(t2);
            core.AddTask(t3);
            core.AddTask(t4);
            core.AddTask(t5);
            foreach (int key in core.tasks.Keys) core.ChangeStatus(key);
            Assert.That(core.GetShortestTask() == t1);

        }

        [Test]
        public void FiveDaysToCompleteTest()
        {
            TodoList core = new TodoList();
            DateTime old = new DateTime(1996, 10, 12, 8, 42, 0);
            DateTime now = DateTime.Now;
            Task t1 = new Task("laundry", "chores", 1, false, old);
            Task t2 = new Task("Vacuum", "chores", 2, false, old);
            Task t3 = new Task("dishes", "chores", 3, false, old);
            Task t4 = new Task("dust", "chores", 1, false, now);
            Task t5 = new Task("cook", "chores", 3, false, now);
            core.AddTask(t1);
            core.AddTask(t2);
            core.AddTask(t3);
            foreach (int key in core.tasks.Keys) core.ChangeStatus(key);
            core.AddTask(t4);
            core.AddTask(t5);
            List<Task> oldTasks = [t1, t2, t3];
            Assert.That(core.GetFiveDaysOldTask(), Is.EqualTo(oldTasks));

        }

        [Test]
        public void ListTasksByCategory()
        {
            TodoList core = new TodoList();
            DateTime old = new DateTime(1996, 10, 12, 8, 42, 0);
            DateTime now = DateTime.Now;
            Task t1 = new Task("laundry", "a", 1, false, old);
            Task t2 = new Task("gym", "e", 2, false, old);
            Task t3 = new Task("Walk the dog", "b", 3, false, old);
            Task t4 = new Task("dishes", "c", 1, false, now);
            Task t5 = new Task("football", "d", 3, false, now);
            core.AddTask(t1);
            core.AddTask(t2);
            core.AddTask(t3);
            core.AddTask(t4);
            core.AddTask(t5);
            List<Task> expectedOrder = [t1, t3, t4, t5, t2];
            Assert.That(core.GetTaskByCategory(), Is.EqualTo(expectedOrder));

        }

        #endregion
    }
}