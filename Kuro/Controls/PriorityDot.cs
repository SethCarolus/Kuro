using Avalonia;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

using Kuro.Models;
namespace Kuro.Controls;

public class PriorityDot : Ellipse
{
    public static readonly StyledProperty<PriorityModel?> ValueProperty =
        AvaloniaProperty.Register<PriorityDot, PriorityModel?>(nameof(Value));

    public PriorityModel? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public PriorityDot()
    {
        Width = 12;
        Height = 12;
        IsVisible = false;
        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property != ValueProperty)
            return;

        Fill = Value?.Name?.ToLowerInvariant() switch
        {
            "high" => new SolidColorBrush(Color.Parse("#EF4444")),
            "medium" => new SolidColorBrush(Color.Parse("#EAB308")),
            "low" => new SolidColorBrush(Color.Parse("#22C55E")),
            _ => new SolidColorBrush(Color.Parse("#9CA3AF"))
        };

        IsVisible = Value != null;
    }
}