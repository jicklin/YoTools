using System;
using YoTools.ViewModels.Tools;
using YoTools.Views.Tools;

namespace YoTools.Tools;

/// <summary>
/// 时间戳工具
/// </summary>
public class TimestampTool : ToolBase
{
    public override string Name => "时间戳工具";
    public override string Description => "时间戳与日期转换、时间计算";
    public override string IconPath => "M12 2C6.5 2 2 6.5 2 12s4.5 10 10 10 10-4.5 10-10S17.5 2 12 2m0 18c-4.41 0-8-3.59-8-8s3.59-8 8-8 8 3.59 8 8-3.59 8-8 8m.5-13H11v6l5.25 3.15.75-1.23-4.5-2.67V7z";
    public override string Category => "转换工具";
    public override Type ViewType => typeof(TimestampToolView);
    public override Type ViewModelType => typeof(TimestampToolViewModel);
}
