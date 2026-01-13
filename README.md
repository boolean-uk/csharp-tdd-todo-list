# Todo List

## Learning Objectives
- Use user stories to create a domain model
- Use the Red Green Refactor approach to create source code from tests

## Set up instructions
- Fork this repository and clone the forked version to your machine
- Open the tdd-todo-list.sln in Visual Studio.

## Exercise Instructions

It may be beneficial to work in groups during the design phase of this exercise.

1. Create domain models based on the requirements outlined below. It's recommended that you put a good effort into this step, it'll make the next steps much easier.
2. Add your domain model to either a file named `domain-model.md` or as a screenshot.
3. There is an empty class named `TodoList` in `./tdd-todo-list.CSharp.Main/TodoList.cs`, you should write your source code in here after you open the `tdd-todo-list.sln` with Visual Studio
4. There is an almost empty test class in `./tdd-todo-list.CSharp.Test/CoreTests.cs`, you should write your tests in here. There is an example test to help you with the format, use the tests in previous exercises to help guide you in using the `Assertions` class 
5. For each requirement below, use the Red Green Refactor approach to create a single test and then make it pass by writing source code. It's important to practice writing the test first, don't rob yourself of learning this vital skill.

Note: You are welcome to change any code in this project.  The code provided is just for a guide.

## Core Requirements

- I want to add tasks to my todo list.
- I want to see all the tasks in my todo list.
- I want to change the status of a task between incomplete and complete.
- I want to be able to get only the complete tasks.
- I want to be able to get only the incomplete tasks.
- I want to search for a task and receive a message that says it wasn't found if it doesn't exist.
- I want to remove tasks from my list.
- I want to see all the tasks in my list ordered alphabetically in ascending order.
- I want to see all the tasks in my list ordered alphabetically in descending order.
- I want to prioritise tasks e.g. low, medium, high
- I want to list all tasks by priority

## Domain Model - Core

| Classes         | Methods/Properties                                 | Scenario                        | Outputs          |
|-----------------|----------------------------------------------------|---------------------------------|------------------
|ToDoList.cs	  |AddTask(string task)                                |add keyvalue pair off task:status|nothing - void
|ToDoList.cs      |GetTodoCount()									   |return the amount of active tasks|the result of a*b
|ToDoList.cs      |Private dictionary to store tasks and corresponding status
|ToDoList.cs      |ContainsTask(string task)                           |see if task is stored in todolist|true/false  
|ToDoList.cs      |ChangeStatus(string task, string status)            |change status of a task			 |nothing - void 
|ToDoList.cs      |GetCompletedTask()								   |wanted a list of completed task	 |list of completed tasks
|ToDoList.cs      |GetInCompletedTask()								   |wanted a list of incompleted task|list of incompleted tasks
|ToDoList.cs      |RetrieveTask()									   |retrieve a specific task	     |task: status string
|ToDoList.cs      |RemoveTask()										   |remove a task					 |nothing - void
|ToDoList.cs      |AscendingOrder()								       |a list of all task in ascending	 |list of task in ascending order
|ToDoList.cs      |DescendingOrder()								   |a list of all task in descending |list of task in descending order


## Extension Requirements

Work on these only after you have completed the core requirements. You may need to make changes to your domain model and / or your core code to complete these.

You will see a `.gitkeep` file in each of those directories, you can safely ignore them. They're just there to make sure the directories are pushed to the repository when they're empty.

- I want to be able to get a task by a unique ID.
- I want to update the name of a task by providing its ID and a new name.
- I want to be able to change the status of a task by providing its ID.
- I want to be able to see the date and time that I created each task.
- I want to be able to see the date and time that I completed a task.
- I want to know which task took the longest amount of time to complete.
- I want to know which task took the shortest amount of time to complete.
- I want to know which tasks took longer than 5 days to complete.
- I want to categorise tasks e.g. study, work, admin etc
- I want to list all tasks by category

## Domain Model - Extension


| Classes				| Methods/Properties                                 | Scenario                        | Outputs          |
|-----------------		|----------------------------------------------------|---------------------------------|------------------
|ToDoListExtension.cs	|Private dictionary to store tasks and corresponding status
|ToDoListExtension.cs	|Private dictionary to map a ID number to a task
|ToDoListExtension.cs   |Private dictionary to map a ID number to a Date
|ToDoListExtension.cs   |AddTask(string task, int id)                        |creating a task				   |nothing - void  
|ToDoListExtension.cs   |RetrieveTaskByID(int id)							 |finding a task through a id	   |a task 
|ToDoListExtension.cs   |ChangeTaskName(int id, string name)				 |changing the name of a task	   |nothing - void
|ToDoListExtension.cs   |TaskExist(string task)								 |check if task exists			   |true/false
|ToDoListExtension.cs   |ChangeTaskStatusByID(int id, string status)		 |change status of a task		   |nothing - void
|ToDoListExtension.cs	|GetStatus(string task)								 |returning the status of a task   |status of a task
|ToDoListExtension.cs	|DisplayDate(int id)							     |displaying date of a task		   |string representation of the date



## Test Output

When you run a test, it's either going to pass or fail. When it fails, you'll be presented with a big red X next to the test. It is very important to learn to recognize those errors and be able to debug them. 

We can see in the screenshot below that we are failing all of the tests. To check why a test is failing I can click the test that interests me and then at the bottom left we can see that I have a message and a Stack Trace.

The stack trace details in which classes & files the failure happened, and gives you a line number at the end. Most of the lines in the stack trace are irrelevant most of the time, you want to try and identify the files that you're actually working with.


stream of text. This is called a stack trace and, though intimidating, does contain some useful information.

One of the core skills of a developer is debugging stack traces like this. The stack trace details in which classes & files the failure happened, and gives you a line number at the end. Most of the lines in the stack trace are irrelevant most of the time, you want to try and identify the files that you're actually working with.

In the sample screenshot below, we've tried to complete the first step of the exercise but provided an invalid value. Then we run the test associated with it and we see a big red stack trace, a test failure.

At the top, we see `expected: 512 but was: 0`. This means the test expected the value to be 512, but the value the student provided was 0.

In the stack trace itself, we see this line: `1.  at csharp_fundamentals_primitive_types.Test.CoreTests.twoShouldBe512() in C:\Dev\boolean\csharp\fundamentals\csharp-fundamentals-primitive-types\src\csharp-fundamentals-primitive-types.Test\CoreTests.cs:line 17`. This is helpful! This tells us the exact line in the `CoreTests.cs` file (line 17) where the failure happened, as well as the method name (twoShouldBe512), helping us to identify where the issue began. This is the kind of thing you need to look for; a relevant file name, method name, class name and line number to give you a good starting point for debugging.

![](./assets/test-failure.png)
