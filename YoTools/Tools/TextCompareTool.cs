using System;
using YoTools.ViewModels.Tools;
using YoTools.Views.Tools;

namespace YoTools.Tools;

/// <summary>
/// 文本比较工具
/// </summary>
public class TextCompareTool : ToolBase
{
    public override string Name => "文本比较";
    public override string Description => "比较两段文本的差异";
    public override string IconPath => "M19 3H5c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h14c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2m0 16H5V5h14v14M12 17h5v-2h-5v2m-7-4h12v-2H5v2m0-4h12V7H5v2";
    public override string Category => "文本工具";
    public override Type ViewType => typeof(TextCompareToolView);
    public override Type ViewModelType => typeof(TextCompareToolViewModel);
}
