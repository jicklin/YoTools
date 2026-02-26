using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace YoTools.Tools;

/// <summary>
/// 工具注册中心，负责发现和管理所有工具
/// </summary>
public class ToolRegistry
{
    private static readonly Lazy<ToolRegistry> _instance = new(() => new ToolRegistry());
    public static ToolRegistry Instance => _instance.Value;
    
    private readonly List<ITool> _tools = new();
    
    public IReadOnlyList<ITool> Tools => _tools.AsReadOnly();
    
    private ToolRegistry()
    {
        DiscoverTools();
    }
    
    /// <summary>
    /// 自动发现并注册所有工具
    /// </summary>
    private void DiscoverTools()
    {
        var toolTypes = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => typeof(ITool).IsAssignableFrom(t) 
                        && !t.IsInterface 
                        && !t.IsAbstract
                        && t.GetConstructor(Type.EmptyTypes) != null);
        
        foreach (var toolType in toolTypes)
        {
            try
            {
                if (Activator.CreateInstance(toolType) is ITool tool)
                {
                    _tools.Add(tool);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to create tool instance: {toolType.Name}, Error: {ex.Message}");
            }
        }
        
        // 按分类和名称排序
        _tools.Sort((a, b) =>
        {
            var categoryCompare = string.Compare(a.Category, b.Category, StringComparison.Ordinal);
            return categoryCompare != 0 
                ? categoryCompare 
                : string.Compare(a.Name, b.Name, StringComparison.Ordinal);
        });
    }
    
    /// <summary>
    /// 按分类获取工具
    /// </summary>
    public IEnumerable<ITool> GetToolsByCategory(string category)
    {
        return _tools.Where(t => t.Category == category);
    }
    
    /// <summary>
    /// 获取所有分类
    /// </summary>
    public IEnumerable<string> GetCategories()
    {
        return _tools.Select(t => t.Category).Distinct().OrderBy(c => c);
    }
}
