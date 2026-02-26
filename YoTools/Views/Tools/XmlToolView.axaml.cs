using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using YoTools.ViewModels.Tools;

namespace YoTools.Views.Tools;

public partial class XmlToolView : UserControl
{
    public XmlToolView()
    {
        InitializeComponent();
        // 为高亮输出区注册点击事件实现单击复制 token
        AddHandler(PointerReleasedEvent, OnTokenClicked, handledEventsToo: true);
    }
    
    private void OnTokenClicked(object? sender, PointerReleasedEventArgs e)
    {
        if (e.InitialPressMouseButton != MouseButton.Right)
            return;
            
        // 从点击位置查找 token 数据上下文
        if (e.Source is Visual visual)
        {
            var current = visual;
            while (current != null)
            {
                if (current.DataContext is XmlToken token && token.IsCopyable)
                {
                    if (DataContext is XmlToolViewModel vm)
                    {
                        vm.CopyTokenCommand.Execute(token);
                    }
                    break;
                }
                current = current.GetVisualParent();
            }
        }
    }
}
