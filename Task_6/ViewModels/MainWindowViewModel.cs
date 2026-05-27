using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Task_6.Models;

namespace Task_6.ViewModels;

public enum AppTheme
{
    Light,
    Dark,
    System
}

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty] private AppTheme _selectedTheme = AppTheme.System;

    public ObservableCollection<AppTheme> Themes { get; } = new()
    {
        AppTheme.Light,
        AppTheme.Dark,
        AppTheme.System
    };
    
    public ObservableCollection<TaskItem>? TaskItems { get; } = new()
    {
        new TaskItem(true, "Task_1", TaskPriority.Low, DateTimeOffset.Now),
        new TaskItem(false, "Task_2", TaskPriority.Normal, DateTimeOffset.Now),
        new TaskItem(false, "Task_3", TaskPriority.High, DateTimeOffset.Now.AddDays(-1))
    };

    [ObservableProperty] private string? _userName;
    [ObservableProperty] private AppTheme _theme;
    [ObservableProperty] private int _fontSize = 16;
    [ObservableProperty] private bool _autoSave;
    [ObservableProperty] private bool _showClues;

    [ObservableProperty] private string? _settingsStatus;
    [ObservableProperty] private string? _newTaskTitle;

    [RelayCommand]
    public void Apply()
    {
        SettingsStatus = "Settings were accepted";
    }

    [RelayCommand]
    public void Cancel()
    {
        UserName = "";
        SelectedTheme = AppTheme.System;
        FontSize = 16;
        AutoSave = false;
        ShowClues = false;
        
        SettingsStatus = "Settings were canceled";
    }

    [RelayCommand]
    public void AddTask()
    {
        if (string.IsNullOrWhiteSpace(NewTaskTitle))
        {
            return;
        }
        
        TaskItems?.Add(new TaskItem(false, NewTaskTitle, TaskPriority.Low, DateTimeOffset.Now));
        NewTaskTitle = string.Empty;
    }
}