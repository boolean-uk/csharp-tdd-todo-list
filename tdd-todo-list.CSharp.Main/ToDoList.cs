namespace tdd_todo_list.CSharp.Main
{

    public class TodoList
    {
        private List<Task> ListOfTasks = new List<Task>();

        public List<Task> GetAll()
        {
            return ListOfTasks;
        }

        public List<Task> SortAscending()
        {
            return ListOfTasks.OrderBy(t => t.Title).ToList();
        }

        public List<Task> SortDescending()
        {
            return ListOfTasks.OrderByDescending(t => t.Title).ToList();
        }

        public Task FindByTitle(string title)
        {
            foreach (var task in ListOfTasks)
            {
                if (task.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                {
                    return task;
                }
            }
            return null;
        }

        // Extension
        public Task FindById(int id)
        {
            foreach (var task in ListOfTasks)
            {
                if (task.Id == id)
                {
                    return task;
                }
            }
            return null;
        }

        public bool Remove(int taskId)
        {
            var taskToRemove = ListOfTasks.FirstOrDefault(t => t.Id == taskId);
            if (taskToRemove != null)
            {
                ListOfTasks.Remove(taskToRemove);
                return true;
            }
            return false;
        }

        // Extension
        public bool UpdateTitle(int id, string newTitle)
        {
            foreach (var task in ListOfTasks)
            {
                if (task.Id == id)
                {
                    task.Title = newTitle;
                    return true;
                }
            }
            return false;
        }

        // Extension
        public bool ChangeStatus(int id, TaskStatus status)
        {
            foreach (var task in ListOfTasks)
            {
                if (task.Id == id)
                {
                    task.Status = status;
                    return true;
                }
            }
            return false;
        }


        public void Add(string title, Priority priority, Category category)
        {
            Task task = new Task(title, priority, category);
            ListOfTasks.Add(task);
        }

        public List<Task> GetCompleted()
        {
            List<Task> completedTasks = new List<Task>();
            foreach (var task in ListOfTasks)
            {
                if (task.Status == TaskStatus.Complete)
                {
                    completedTasks.Add(task);
                }
            }
            return completedTasks;
        }

        public List<Task> GetInComplete()
        {
            List<Task> incompleteTasks = new List<Task>();
            foreach (var task in ListOfTasks)
            {
                if (task.Status == TaskStatus.Incomplete)
                {
                    incompleteTasks.Add(task);
                }
            }
            return incompleteTasks;
        }

        public List<Task> ListByPriority(Priority priority)
        {
            List<Task> priorityTasks = new List<Task>();
            foreach (var task in ListOfTasks)
            {
                if (task.Priority == priority)
                {
                    priorityTasks.Add(task);
                }
            }
            return priorityTasks;
        }


        // Extension
        public List<Task> ListByCategory(Category category)
        {
            List<Task> listByCategory = new List<Task>();
            foreach (var task in ListOfTasks) {
                if (task.Category == category)
                {
                    listByCategory.Add(task);
                }
            }
            return listByCategory;
        }


        // Extension
        public Task LongestTask()
        {
            TimeSpan timeToCompleted;
            TimeSpan currentLongest = TimeSpan.Zero;
            Task longestTask = null;
            foreach (var task in ListOfTasks)
            {
                if (task.CompletedAt != null)
                {
                    timeToCompleted = (TimeSpan)(task.CompletedAt - task.CreatedAt);
                    if (timeToCompleted > currentLongest)
                    {
                        currentLongest = timeToCompleted;
                        longestTask = task;
                    }
                }

            }
            return longestTask;
        }

        // Extension
        public Task ShortestTask()
        {
            TimeSpan timeToCompleted;
            TimeSpan currentLongest = TimeSpan.MaxValue;
            Task longestTask = null;
            foreach (var task in ListOfTasks)
            {
                if (task.CompletedAt != null)
                {
                    timeToCompleted = (TimeSpan)(task.CompletedAt - task.CreatedAt);
                    if (timeToCompleted < currentLongest)
                    {
                        currentLongest = timeToCompleted;
                        longestTask = task;
                    }
                }

            }
            return longestTask;
        }

        // Extension
        public List<Task> TasksLongerThan(TimeSpan duration)
        {
            TimeSpan timeToCompleted;
            List<Task> listTasksLongerThanDuration = new List<Task>();
            foreach (var task in ListOfTasks)
            {
                if (task.CompletedAt != null)
                {
                    timeToCompleted = (TimeSpan)(task.CompletedAt - task.CreatedAt);
                    if (timeToCompleted > duration)
                    {
                        listTasksLongerThanDuration.Add(task);
                    }
                }
            }
            return listTasksLongerThanDuration;
        }
    }
}
