using System;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using YoTools.Tools;

namespace YoTools.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private ObservableCollection<ToolItemViewModel> _tools = new();
    
    [ObservableProperty]
    private ToolItemViewModel? _selectedTool;
    
    [ObservableProperty]
    private ObservableCollection<TabItemViewModel> _openTabs = new();
    
    [ObservableProperty]
    private TabItemViewModel? _selectedTab;
    
    [ObservableProperty]
    private bool _isSidebarExpanded = true;
    
    [ObservableProperty]
    private string _statusMessage = "就绪";
    
    public MainViewModel()
    {
        LoadTools();
    }
    
    private void LoadTools()
    {
        var registry = ToolRegistry.Instance;
        foreach (var tool in registry.Tools)
        {
            Tools.Add(new ToolItemViewModel(tool));
        }
    }
    
    [RelayCommand]
    private void OpenTool(ToolItemViewModel? toolItem)
    {
        if (toolItem == null) return;
        
        // 检查是否已经打开
        var existingTab = OpenTabs.FirstOrDefault(t => t.ToolName == toolItem.Name);
        if (existingTab != null)
        {
            SelectedTab = existingTab;
            return;
        }
        
        // 创建新标签页
        try
        {
            var viewModel = Activator.CreateInstance(toolItem.Tool.ViewModelType) as ViewModelBase;
            var view = Activator.CreateInstance(toolItem.Tool.ViewType) as UserControl;
            
            if (view != null && viewModel != null)
            {
                view.DataContext = viewModel;
                
                var newTab = new TabItemViewModel
                {
                    ToolName = toolItem.Name,
                    Header = toolItem.Name,
                    Content = view,
                    ViewModel = viewModel
                };
                
                OpenTabs.Add(newTab);
                SelectedTab = newTab;
                StatusMessage = $"已打开: {toolItem.Name}";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"打开工具失败: {ex.Message}";
        }
    }
    
    [RelayCommand]
    private void CloseTab(TabItemViewModel? tab)
    {
        if (tab == null) return;
        
        var index = OpenTabs.IndexOf(tab);
        OpenTabs.Remove(tab);
        
        // 选择相邻的标签页
        if (OpenTabs.Count > 0)
        {
            SelectedTab = OpenTabs[Math.Max(0, Math.Min(index, OpenTabs.Count - 1))];
        }
        else
        {
            SelectedTab = null;
        }
        
        StatusMessage = "就绪";
    }
    
    [RelayCommand]
    private void ToggleSidebar()
    {
        IsSidebarExpanded = !IsSidebarExpanded;
    }
}

public partial class ToolItemViewModel : ViewModelBase
{
    public ITool Tool { get; }
    
    public string Name => Tool.Name;
    public string Description => Tool.Description;
    public string IconPath => Tool.IconPath;
    public string Category => Tool.Category;
    
    public ToolItemViewModel(ITool tool)
    {
        Tool = tool;
    }
}

public partial class TabItemViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _toolName = string.Empty;
    
    [ObservableProperty]
    private string _header = string.Empty;
    
    [ObservableProperty]
    private object? _content;
    
    [ObservableProperty]
    private ViewModelBase? _viewModel;
}