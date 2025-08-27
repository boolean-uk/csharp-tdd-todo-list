| **Class**  | **Method** / Property                     | **Scenario**                                          | **Output** / **Description** |
| ---------- | ----------------------------------------- | ----------------------------------------------------- | ---------------------------- |
| `ToDoList` | `Add(string title, Priority priority)`    | Add a task with a title and priority                  | `void`                       |
| `ToDoList` | `Remove(int taskId)`                      | Remove a task from the list                           | `bool` (success/fail)        |
| `ToDoList` | `GetAll()`                                | View all tasks                                        | `List<Task>`                 |
| `ToDoList` | `GetCompleted()`                          | View only completed tasks                             | `List<Task>`                 |
| `ToDoList` | `GetIncomplete()`                         | View only incomplete tasks                            | `List<Task>`                 |
| `ToDoList` | `FindByTitle(string title)`               | Search for a task by its title                        | `Task` or `null`             |
| `ToDoList` | `FindById(int id)`                        | Search for a task by its unique ID                    | `Task` or `null`             |
| `ToDoList` | `UpdateTitle(int id, string newTitle)`    | Update the name of a task by providing its ID         | `bool` (success/fail)        |
| `ToDoList` | `ChangeStatus(int id, TaskStatus status)` | Change the status of a task by providing its ID       | `bool` (success/fail)        |
| `ToDoList` | `SortAscending()`                         | View all tasks sorted alphabetically A → Z            | `List<Task>`                 |
| `ToDoList` | `SortDescending()`                        | View all tasks sorted alphabetically Z → A            | `List<Task>`                 |
| `ToDoList` | `ListByPriority(Priority priority)`       | View tasks filtered by priority                       | `List<Task>`                 |
| `ToDoList` | `ListByCategory(Category category)`       | View tasks filtered by category                       | `List<Task>`                 |
| `ToDoList` | `LongestTask()`                           | Find the task that took the longest time to complete  | `Task`                       |
| `ToDoList` | `ShortestTask()`                          | Find the task that took the shortest time to complete | `Task`                       |
| `ToDoList` | `TasksLongerThan(TimeSpan duration)`      | Find tasks that took longer than a specified duration | `List<Task>`                 |
| `Task`     | `Id`                                      | Unique identifier for each task                       | `int`                        |
| `Task`     | `Title`                                   | The name/title of the task                            | `string`                     |
| `Task`     | `Status`                                  | Current status (Complete/Incomplete)                  | `TaskStatus`                 |
| `Task`     | `Priority`                                | Priority level of the task                            | `Priority`                   |
| `Task`     | `Category`                                | Category of the task (e.g., Study, Work, Admin)       | `Category`                   |
| `Task`     | `CreatedAt`                               | Date and time the task was created                    | `DateTime`                   |
| `Task`     | `CompletedAt`                             | Date and time the task was completed                  | `DateTime?` (nullable)       |
| `Task`     | `MarkComplete()`                          | Mark a task as complete and record completion time    | `void`                       |
| `Task`     | `MarkIncomplete()`                        | Mark a task as incomplete and reset completion time   | `void`                       |
