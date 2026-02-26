using System;
using YoTools.ViewModels.Tools;
using YoTools.Views.Tools;

namespace YoTools.Tools;

/// <summary>
/// 密码生成工具
/// </summary>
public class PasswordGeneratorTool : ToolBase
{
    public override string Name => "密码生成";
    public override string Description => "自定义生成安全随机密码";
    public override string IconPath => "M12 17a2 2 0 0 1-2-2c0-1.11.89-2 2-2a2 2 0 0 1 2 2 2 2 0 0 1-2 2m6 3V10H6v10h12m0-12a2 2 0 0 1 2 2v10a2 2 0 0 1-2 2H6a2 2 0 0 1-2-2V10c0-1.11.89-2 2-2h1V6a5 5 0 0 1 5-5 5 5 0 0 1 5 5v2h1m-6-5a3 3 0 0 0-3 3v2h6V6a3 3 0 0 0-3-3";
    public override string Category => "生成工具";
    public override Type ViewType => typeof(PasswordGeneratorToolView);
    public override Type ViewModelType => typeof(PasswordGeneratorToolViewModel);
}
