using System;
using YoTools.ViewModels.Tools;
using YoTools.Views.Tools;

namespace YoTools.Tools;

/// <summary>
/// 二维码生成与识别工具
/// </summary>
public class QrCodeTool : ToolBase
{
    public override string Name => "二维码工具";
    public override string Description => "生成和识别二维码";
    public override string IconPath => "M3 11h2v2H3v-2m8-6h2v4h-2V5m-2 6h4v4h-2v-2H9v-2m6 0h2v2h2v2h-4v-4m-6 6h2v2H9v-2m6 0h2v4h-2v-2h-2v-2h2v2m-6-6h4v2H9v-2M5 3h6v6H5V3m2 2v2h2V5H7m6-2h6v6h-6V3m2 2v2h2V5h-2M5 13h6v6H5v-6m2 2v2h2v-2H7";
    public override string Category => "编码工具";
    public override Type ViewType => typeof(QrCodeToolView);
    public override Type ViewModelType => typeof(QrCodeToolViewModel);
}
