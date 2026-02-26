using System;
using YoTools.ViewModels.Tools;
using YoTools.Views.Tools;

namespace YoTools.Tools;

/// <summary>
/// XML 格式化工具
/// </summary>
public class XmlTool : ToolBase
{
    public override string Name => "XML 格式化";
    public override string Description => "XML 格式化、压缩与语法高亮";
    public override string IconPath => "M12.89 3l1.96.4L11.11 21l-1.96-.4L12.89 3m6.7 9L16 8.41V5.58L22.42 12 16 18.41v-2.83L19.59 12M7.95 12L4.36 8.41V5.58L-2.06 12l6.42 6.42v-2.83L4.36 12";
    public override string Category => "转换工具";
    public override Type ViewType => typeof(XmlToolView);
    public override Type ViewModelType => typeof(XmlToolViewModel);
}
