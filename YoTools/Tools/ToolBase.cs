using System;

namespace YoTools.Tools;

/// <summary>
/// 工具基类，提供ITool接口的基本实现
/// </summary>
public abstract class ToolBase : ITool
{
    public abstract string Name { get; }
    public abstract string Description { get; }
    public abstract string IconPath { get; }
    public virtual string Category => "通用工具";
    public abstract Type ViewType { get; }
    public abstract Type ViewModelType { get; }
}
