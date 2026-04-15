Student Task Tracker

This project is a Windows Forms application developed in C#.
It allows the user to manage student tasks and courses.

Main features:
- Add, edit and delete tasks
- Add courses
- Save data in SQLite database
- Import tasks from a text file
- Export tasks to a text file
- Asynchronous task loading
- Dynamic display of high priority tasks
- Object-oriented structure with inheritance, polymorphism, abstraction, interface, enum and delegate
- Custom exception handling

Requirement coverage:
- Multiple classes: TaskItem, ExamItem, Course, DatabaseManager, FileManager, TaskNotifier
- Inheritance: TaskItem and ExamItem inherit from AcademicItem
- Polymorphism: derived classes override GetDetails()
- Encapsulation: validated properties and private backing fields are used
- Abstract class: AcademicItem
- Interface: IExportable implemented by TaskItem
- Enum: PriorityLevel
- Delegate/event: TaskChangedHandler and TaskNotifier
- Text file operations: FileManager import/export
- Custom exception: InvalidTaskDataException
- Multiple forms: MainForm, TaskForm, CourseForm
- Dynamic UI: High priority task labels are created at runtime
- Database CRUD: SQLite through Microsoft.Data.Sqlite
- Background operation: async load with Task.Run

How to run:
1. Open StudentTaskTracker.csproj in Visual Studio.
2. Restore NuGet packages.
3. Build and run.


