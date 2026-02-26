using System;
using YoTools.ViewModels.Tools;
using YoTools.Views.Tools;

namespace YoTools.Tools;

/// <summary>
/// AES 加解密工具
/// </summary>
public class AesTool : ToolBase
{
    public override string Name => "AES 加解密";
    public override string Description => "AES 加密 / 解密，支持 ECB/CBC 模式";
    public override string IconPath => "M12.65 10A5.99 5.99 0 0 0 7 6c-3.31 0-6 2.69-6 6s2.69 6 6 6a5.99 5.99 0 0 0 5.65-4H17v4h4v-4h2v-4H12.65M7 14c-1.1 0-2-.9-2-2s.9-2 2-2 2 .9 2 2-.9 2-2 2";
    public override string Category => "加密工具";
    public override Type ViewType => typeof(AesToolView);
    public override Type ViewModelType => typeof(AesToolViewModel);
}
