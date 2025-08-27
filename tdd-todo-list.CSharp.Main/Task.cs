public enum TaskStatus
{
    Incomplete,
    Complete
}

public enum Priority
{
    Low,
    Medium,
    High
}

public enum Category
{
    Work,
    Shopping,
    Reading
}

public class Task
{
    private static int _idCounter = 1;
    public int Id { get; set; }
    public string Title { get; set; }
    public TaskStatus Status { get; set; }
    public Priority Priority { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public Category Category { get; set; }

    public Task(string title, Priority priority, Category category)
    {
        Id = _idCounter++;
        Title = title;
        Priority = priority;
        Status = TaskStatus.Incomplete;
        CreatedAt = DateTime.Now;
        Category = category;
        CompletedAt = null;
    }

    public void MarkComplete()
    {
        Status = TaskStatus.Complete;
        CompletedAt = DateTime.Now;
    }

    public void MarkIncomplete()
    {
        Status = TaskStatus.Incomplete;
        CompletedAt = null;
    }

    public static void ResetIdCounter()
    {
        _idCounter = 1;
    }
}
