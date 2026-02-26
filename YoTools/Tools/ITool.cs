using System;

namespace YoTools.Tools;

/// <summary>
/// 工具插件接口，所有工具都需要实现此接口
/// </summary>
public interface ITool
{
    /// <summary>
    /// 工具名称
    /// </summary>
    string Name { get; }
    
    /// <summary>
    /// 工具描述
    /// </summary>
    string Description { get; }
    
    /// <summary>
    /// 工具图标（SVG路径数据）
    /// </summary>
    string IconPath { get; }
    
    /// <summary>
    /// 工具分类
    /// </summary>
    string Category { get; }
    
    /// <summary>
    /// 视图类型
    /// </summary>
    Type ViewType { get; }
    
    /// <summary>
    /// ViewModel类型
    /// </summary>
    Type ViewModelType { get; }
}
