using Avalonia;
using Avalonia.Controls;
using KuroCore;

namespace Kuro.Controls;

public class PriorityPill : Button
{
    public static readonly StyledProperty<Priority?> ValueProperty =
        AvaloniaProperty.Register<PriorityPill, Priority?>(nameof(Value));

    public Priority? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public PriorityPill()
    {
        IsVisible = false;
        IsHitTestVisible = false;
        Focusable = false;

        // fixed width so the chip is a consistent size, plus a small gap after it
        MinWidth = 72;
        Margin = new Thickness(0, 0, 10, 0);

        HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Center;
        VerticalContentAlignment = Avalonia.Layout.VerticalAlignment.Center;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property != ValueProperty)
            return;

        Content = Value?.ToString();
        IsVisible = Value != null;
    }
}