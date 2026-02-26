using System;
using YoTools.ViewModels.Tools;
using YoTools.Views.Tools;

namespace YoTools.Tools;

/// <summary>
/// JSON 格式化/验证工具
/// </summary>
public class JsonTool : ToolBase
{
    public override string Name => "JSON 工具";
    public override string Description => "格式化、压缩、验证 JSON";
    public override string IconPath => "M4 4a2 2 0 0 0-2 2v4a2 2 0 0 1-2 2 2 2 0 0 1 2 2v4a2 2 0 0 0 2 2h2v-2H4v-5a2 2 0 0 0-2-2 2 2 0 0 0 2-2V4h2V2H4M20 4a2 2 0 0 1 2 2v4a2 2 0 0 0 2 2 2 2 0 0 0-2 2v4a2 2 0 0 1-2 2h-2v-2h2v-5a2 2 0 0 1 2-2 2 2 0 0 1-2-2V4h-2V2h2";
    public override string Category => "编码工具";
    public override Type ViewType => typeof(JsonToolView);
    public override Type ViewModelType => typeof(JsonToolViewModel);
}
