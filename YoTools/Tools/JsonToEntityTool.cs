using System;
using YoTools.ViewModels.Tools;
using YoTools.Views.Tools;

namespace YoTools.Tools;

/// <summary>
/// JSON 转实体类工具
/// </summary>
public class JsonToEntityTool : ToolBase
{
    public override string Name => "JSON 转实体类";
    public override string Description => "JSON 转 C#/Java/Kotlin/TypeScript 实体类";
    public override string IconPath => "M4 4a2 2 0 0 0-2 2v4a2 2 0 0 1-2 2 2 2 0 0 1 2 2v4a2 2 0 0 0 2 2h2v-2H4v-5a2 2 0 0 0-2-2 2 2 0 0 0 2-2V4h2V2H4M20 4a2 2 0 0 1 2 2v4a2 2 0 0 0 2 2 2 2 0 0 0-2 2v4a2 2 0 0 1-2 2h-2v-2h2v-5a2 2 0 0 1 2-2 2 2 0 0 1-2-2V4h-2V2h2";
    public override string Category => "转换工具";
    public override Type ViewType => typeof(JsonToEntityToolView);
    public override Type ViewModelType => typeof(JsonToEntityToolViewModel);
}
