using System;
using YoTools.ViewModels.Tools;
using YoTools.Views.Tools;

namespace YoTools.Tools;

/// <summary>
/// Base64 编解码工具
/// </summary>
public class Base64Tool : ToolBase
{
    public override string Name => "Base64 工具";
    public override string Description => "Base64 编码与解码";
    public override string IconPath => "M3 3h8v2H3V3m10 0h8v2h-8V3M3 7h8v2H3V7m10 0h8v2h-8V7M3 11h8v2H3v-2m10 0h8v2h-8v-2M3 15h8v2H3v-2m10 0h8v2h-8v-2M3 19h8v2H3v-2m10 0h8v2h-8v-2";
    public override string Category => "编码工具";
    public override Type ViewType => typeof(Base64ToolView);
    public override Type ViewModelType => typeof(Base64ToolViewModel);
}
