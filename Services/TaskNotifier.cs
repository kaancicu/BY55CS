namespace StudentTaskTracker.Services;

public delegate void TaskChangedHandler(string message);

public class TaskNotifier
{
    public event TaskChangedHandler? OnTaskChanged;

    public void Notify(string message)
    {
        OnTaskChanged?.Invoke(message);
    }
}
