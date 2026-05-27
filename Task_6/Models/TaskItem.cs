using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Task_6.Models;

public enum TaskPriority
{
    Low,
    Normal,
    High
}

public partial class TaskItem : ObservableObject
{
    public ObservableCollection<TaskPriority> TaskPriorities { get; } = new()
    {
        TaskPriority.Low,
        TaskPriority.Normal,
        TaskPriority.High
    };
    
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(IsOverdue))] private bool _isDone;
    [ObservableProperty] private string _title;
    [ObservableProperty] private TaskPriority _priority;
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(IsOverdue))] private DateTimeOffset _dueDate;

    public TaskItem(bool isDone, string title, TaskPriority priority, DateTimeOffset dueDate)
    {
        IsDone = isDone;
        Title = title;
        Priority = priority;
        DueDate = dueDate;
    }
    
    public bool IsOverdue => DueDate.Date < DateTimeOffset.Now.Date && !IsDone;
}