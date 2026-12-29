using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Engine;

public class CellZoomView : Decorator
{
    public static readonly DependencyProperty CellSizeProperty = DependencyProperty.Register(
        nameof(CellSize), 
        typeof(double), 
        typeof(CellZoomView), 
        new FrameworkPropertyMetadata(256.0, FrameworkPropertyMetadataOptions.AffectsMeasure)
    );

    public static readonly DependencyProperty RowsProperty = DependencyProperty.Register(
        nameof(Rows), 
        typeof(int), 
        typeof(CellZoomView), 
        new FrameworkPropertyMetadata(1, FrameworkPropertyMetadataOptions.AffectsMeasure)
    );

    public static readonly DependencyProperty ColumnsProperty = DependencyProperty.Register(
        nameof(Columns), 
        typeof(int), 
        typeof(CellZoomView), 
        new FrameworkPropertyMetadata(1, FrameworkPropertyMetadataOptions.AffectsMeasure)
    );

    public static readonly DependencyProperty RowProperty = DependencyProperty.Register(
        nameof(Row), 
        typeof(double), 
        typeof(CellZoomView), 
        new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsArrange)
    );

    public static readonly DependencyProperty ColumnProperty = DependencyProperty.Register(
        nameof(Column), 
        typeof(double), 
        typeof(CellZoomView), 
        new FrameworkPropertyMetadata( 0.0, FrameworkPropertyMetadataOptions.AffectsArrange)
    );

    public RotateTransform RotTrans { get; } = new();

    public double Row
    {
        get => (double)GetValue(RowProperty);
        set => SetValue(RowProperty, value);
    }

    public double Column
    {
        get => (double)GetValue(ColumnProperty);
        set => SetValue(ColumnProperty, value);
    }

    public double CellSize
    {
        get => (double)GetValue(CellSizeProperty);
        set => SetValue(CellSizeProperty, value);
    }

    public int Rows
    {
        get => (int)GetValue(RowsProperty);
        set => SetValue(RowsProperty, value);
    }

    public int Columns
    {
        get => (int)GetValue(ColumnsProperty);
        set => SetValue(ColumnsProperty, value);
    }

    public double Angle
    {
        get => RotTrans.Angle;
        set => RotTrans.Angle = value;
    }

    public CellZoomView()
    {
        BindingOperations.SetBinding(
            target: this,
            dp: WidthProperty,
            binding: new Binding
            {
                Source = this,
                Path = new PropertyPath(CellSizeProperty)
            }
        );
        BindingOperations.SetBinding(
            target: this,
            dp: HeightProperty,
            binding: new Binding
            {
                Source = this,
                Path = new PropertyPath(CellSizeProperty)
            }
        );
        BindingOperations.SetBinding(
            target: RotTrans,
            dp: RotateTransform.CenterXProperty,
            binding: new Binding
            {
                Source = this,
                Path = new PropertyPath(CellSizeProperty),
                Converter = new LinearTransformConverter(0.5)
            }
        );
        BindingOperations.SetBinding(
            target: RotTrans,
            dp: RotateTransform.CenterYProperty,
            binding: new Binding
            {
                Source = this,
                Path = new PropertyPath(CellSizeProperty),
                Converter = new LinearTransformConverter(0.5)
            }
        );
        ClipToBounds = true;
        RenderTransform = RotTrans;
    }

    public void AnimateShift(Direction direction)
    {
        var targetAngle = GetAngleFromDirection(direction, Angle);
        var world = GetDirectionFromAngle(targetAngle);
        AnimateShift((int)Row - world.TranslateVerticalDelta(1), (int)Column + world.TranslateHorizontalDelta(1), targetAngle);
    }

    public void AnimateShift(int row, int column, Direction direction)
    {
        direction = Direction.Forward.AntiClockwise(direction.ClockwiseDelta(GetDirectionFromAngle(Angle)));
        var targetAngle = GetAngleFromDirection(direction, Angle);
        AnimateShift(row, column, targetAngle);
    }

    public void AnimateShift(int row, int column, double angle)
    {
        var d = TimeSpan.FromSeconds(1);
        BeginAnimation(RowProperty, new DoubleAnimation(toValue: row, d));
        BeginAnimation(ColumnProperty, new DoubleAnimation(toValue: column, d));
        RotTrans.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation(toValue: angle, d));
    }

    protected override Size MeasureOverride(Size constraint)
    {
        Child?.Measure(new Size(Columns * CellSize, Rows * CellSize));
        return new Size(CellSize, CellSize);
    }

    protected override Size ArrangeOverride(Size arrangeSize)
    {
        Child?.Arrange(new Rect(-Column * CellSize,-Row * CellSize, Columns * CellSize, Rows * CellSize));
        return new Size(CellSize, CellSize);
    }

    public static double GetAngleFromDirection(Direction dir, double currentAngle) => dir switch
    {
        Direction.North => 0,
        Direction.East => 270,
        Direction.South => 180,
        Direction.West => 90,
        Direction.Forward => currentAngle,
        Direction.Right => currentAngle - 90,
        Direction.Backward => currentAngle - 180,
        Direction.Left => currentAngle + 90,
        _ => throw new ArgumentOutOfRangeException(nameof(dir), dir, null)
    };

    public static Direction GetDirectionFromAngle(double angle)
    {
        angle %= 360;
        angle = angle < 0 ? 360 + angle : angle;
        return angle switch
        {
            double.NaN or double.PositiveInfinity or double.NegativeInfinity => throw new ArgumentException($"{nameof(angle)} must be finite.", nameof(angle)),
            >= 315 or < 45.0 => Direction.North,
            >= 45.0 and < 135.0 => Direction.West,
            >= 135.0 and < 225.0 => Direction.South,
            >= 225 and < 315 => Direction.East
        };
    }
}