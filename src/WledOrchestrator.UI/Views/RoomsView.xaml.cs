using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using WledOrchestrator.Core.Models.Rooms;

namespace WledOrchestrator.UI.Views;

public partial class RoomsView : UserControl
{
    public RoomsView()
    {
        InitializeComponent();
    }

    private void SegmentThumb_DragDelta(object sender, DragDeltaEventArgs e)
    {
        if (Keyboard.Modifiers.HasFlag(ModifierKeys.Alt))
        {
            return;
        }

        if (sender is not Thumb thumb || thumb.DataContext is not RoomSegmentPlacement placement)
        {
            return;
        }

        var newStartX = placement.StartX + e.HorizontalChange;
        var newStartY = placement.StartY + e.VerticalChange;

        placement.StartX = Math.Max(0, newStartX);
        placement.StartY = Math.Max(0, newStartY);
        placement.EndX += e.HorizontalChange;
        placement.EndY += e.VerticalChange;
    }

    private void SegmentThumb_MouseMove(object sender, MouseEventArgs e)
    {
        if (!Keyboard.Modifiers.HasFlag(ModifierKeys.Alt) || e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        if (RoomCanvas is null || sender is not Thumb thumb || thumb.DataContext is not RoomSegmentPlacement placement)
        {
            return;
        }

        var cursor = e.GetPosition(RoomCanvas);
        var dx = cursor.X - placement.StartX;
        var dy = cursor.Y - placement.StartY;
        if (Math.Abs(dx) < double.Epsilon && Math.Abs(dy) < double.Epsilon)
        {
            return;
        }

        var angleRadians = Math.Atan2(dy, dx);
        var angleDegrees = angleRadians * 180 / Math.PI;
        placement.RotationDegrees = angleDegrees;

        var length = placement.DisplayLengthCm > 0 ? placement.DisplayLengthCm : Math.Sqrt(Math.Pow(placement.EndX - placement.StartX, 2) + Math.Pow(placement.EndY - placement.StartY, 2));
        if (length <= double.Epsilon)
        {
            length = 50;
        }

        placement.EndX = placement.StartX + Math.Cos(angleRadians) * length;
        placement.EndY = placement.StartY + Math.Sin(angleRadians) * length;
    }
}
