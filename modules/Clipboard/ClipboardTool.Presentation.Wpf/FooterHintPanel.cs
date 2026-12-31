using System.Windows;
using System.Windows.Controls;

namespace ClipboardTool.Presentation.Wpf;

/// <summary>单行时均分组间空隙，放不下时由 WrapPanel 按完整键位组换行。</summary>
public sealed class FooterHintPanel : WrapPanel
{
    // 每组左右各有 1 DIP 外边距，额外留 6 DIP 时组距为 8 DIP。
    private const double MaxExtraGap = 6;
    private double _contentWidth;

    protected override Size MeasureOverride(Size availableSize)
    {
        var size = base.MeasureOverride(availableSize);
        _contentWidth = InternalChildren.Cast<UIElement>().Sum(child => child.DesiredSize.Width);
        if (_contentWidth <= availableSize.Width && InternalChildren.Count > 1)
        {
            size.Width = Math.Min(availableSize.Width, _contentWidth + MaxExtraGap * (InternalChildren.Count - 1));
        }
        return size;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (_contentWidth > finalSize.Width || InternalChildren.Count < 2)
        {
            return base.ArrangeOverride(finalSize);
        }

        var gap = (finalSize.Width - _contentWidth) / (InternalChildren.Count - 1);
        double x = 0;
        foreach (UIElement child in InternalChildren)
        {
            var width = child.DesiredSize.Width;
            child.Arrange(new Rect(x, 0, width, finalSize.Height));
            x += width + gap;
        }
        return finalSize;
    }
}
