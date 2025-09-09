using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tdd_todo_list.CSharp.Main
{
    public class Task
    {
        //int _id;
        public string _name;
        public string _category;
        public int _priority;
        public bool _complete;
        public DateTime _created;
        public Nullable<DateTime> _finished = null;
        public Task(string name, string category, int priority, bool complete, DateTime time) // DateTime?
        {
            _name = name;
            _category = category;
            _priority = priority;
            _complete = complete;
            _created = time;
        }

        public void ChangeStatus()
        {
            this._complete = this._complete == true ? false : true;
            this._finished = this._complete == true ? _finished = DateTime.Now : null;
        }
    }

    public class TodoList
    {
        //List<Task> tasks = new List<Task>();
        public Dictionary<int, Task> tasks = new Dictionary<int, Task>();
        public int currentId = 0;


        public bool AddTask(Task newTask)
        {
            //Task newTask = new Task(name, category, priority, time);
            tasks[++currentId] = newTask;

            return true;
        }

        public Task GetTask(int id)
        {
            return tasks[id];
        }

        public string GetTask(string name)
        {
            foreach (KeyValuePair<int, Task> kvp in tasks)
            {
                if (kvp.Value._name == name)
                {
                    return "Task found";
               
                }
            }
            return "Task not found";
        }

        public List<Task> DisplayTasks(string keyWord = "")
        {
            List<Task> allTasks = new(tasks.Values);

            if (keyWord.ToLower() == "a")
            {
                return allTasks.OrderBy(t => t._name).ToList();
            }

            if (keyWord.ToLower() == "d")
            {
                return allTasks.OrderByDescending(t => t._name).ToList();
            }

            return allTasks;
        }

        public List<Task> GetTaskByStatus(string filter)
        {
            if (filter == "c")
            {
                return tasks.Values.ToList().FindAll(v => v._complete == true);
            }
            return tasks.Values.ToList().FindAll(v => v._complete == false);

        }

        public void RemoveTask(string name)
        {
            foreach (KeyValuePair<int, Task> kvp in tasks)
            {
                if (kvp.Value._name == name)
                {
                    tasks.Remove(kvp.Key);
                    break;
                }
            }
        }

        public List<Task> ListByPriority()
        {
            return tasks.Values.OrderBy(t => t._priority).ToList();
        }

        public void ChangeName(int id, string newName)
        {
            tasks[id]._name = newName;
        }

        public void ChangeStatus(int id)
        {
            tasks[id].ChangeStatus();
        }

        public Task GetLongestTask()
        {
            return tasks.Values.Where(v => (v._finished != null)).MaxBy(v => v._finished)!;
        }

        public Task GetShortestTask()
        {
            return tasks.Values.Where(v => (v._finished != null)).MaxBy(v => v._finished)!;
        }

        public List<Task> GetFiveDaysOldTask()
        {
            return tasks.Values.Where(v => (v._finished - v._created > new TimeSpan(5,0,0))).ToList();
        }

        public List<Task> GetTaskByCategory()
        {
            return tasks.Values.OrderBy(v => v._category).ToList();
        }
    }
}
