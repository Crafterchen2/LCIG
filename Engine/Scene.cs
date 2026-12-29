using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Media3D;

namespace Engine;

public class Scene : Viewport3D
{
    public static readonly CamPosConfig Default = new(0, 0);
    public static readonly CamPosConfig PartyTurn = new(72, 20);
    public static readonly CamPosConfig EnemyTurn = new(72, 200);
    public static readonly CamPosConfig Below = new(120, 0);

    private readonly AxisAngleRotation3D _pitRot = new(new Vector3D(1, 0, 0), Default.Pitch); 
    private readonly AxisAngleRotation3D _yawRot = new(new Vector3D(0, 0, 1), Default.Yaw);

    private readonly ContentControl _floorControl = new();
    private readonly ModelVisual3D _content;

    private readonly Dictionary<uint, Visual3D> _standees = new();
    
    public object? Floor
    {
        get => _floorControl.Content;
        set => _floorControl.Content = value;
    }

    public Transform3D FloorPlaneTransform
    {
        get => _content.Transform;
        set => _content.Transform = value;
    }
    
    public Scene(double floorSize = 1.5, double fov = 120)
    {
        Camera = new PerspectiveCamera
        {
            Position = new Point3D(0, 0, 1),
            LookDirection = new Vector3D(0, 0, -1),
            UpDirection = new Vector3D(0, 1, 0),
            FieldOfView = fov,
            Transform = new Transform3DGroup
            {
                Children = [new RotateTransform3D(_pitRot), new RotateTransform3D(_yawRot)]
            }
        };
        _content = new ModelVisual3D();
        {
            _content.Children.Add(Visual3DFactory.MakeFromVisual(_floorControl, GeometryFactory.MakeHorizontalPlane(new Size(floorSize,floorSize))));
        }
        Children.Add(_content);
    }

    public uint AddStandee((Visual v, Size s)? stand, (Visual v, Size s)? billboard) => AddStandee(stand, billboard, out _);
    public uint AddStandee((Visual v, Size s)? stand, (Visual v, Size s)? billboard, out Visual3D standee)
    {
        if (stand is null && billboard is null) throw new ArgumentException("At least one part must be not null.");
        var standModel = new ModelVisual3D();
        {
            if (stand is {} s)
            {
                standModel.Children.Add(Visual3DFactory.MakeFromVisual(s.v, GeometryFactory.MakeHorizontalPlane(s.s, 1.0/1024.0)));
            }

            if (billboard is { } b)
            {
                var bb = Visual3DFactory.MakeFromVisual(b.v, GeometryFactory.MakeStandingPlane(b.s));
                {
                    bb.Transform = new RotateTransform3D(_yawRot);
                    BindingOperations.SetBinding(
                        target: bb.Visual,
                        dp: OpacityProperty,
                        binding: new Binding
                        {
                            Source = _pitRot,
                            Path = new PropertyPath(AxisAngleRotation3D.AngleProperty),
                            Converter = new AngleToOpacityConverter()
                        }
                    );
                }
                standModel.Children.Add(bb);
            }
        }

        var key = 0u;
        while (key == 0u || _standees.ContainsKey(key))
        {
            key = (uint)Random.Shared.Next();
        }

        _standees[key] = standModel;
        _content.Children.Add(standModel);
        standee = standModel;
        return key;
    }

    public void RemoveStandee(uint id)
    {
        if (!_standees.Remove(id, out var removed)) return;
        _content.Children.Remove(removed);
    }

    public Visual3D? GetStandee(uint id) => _standees.GetValueOrDefault(id);

    public void AnimateRotation(CamPosConfig config) => AnimateRotation(config.Pitch, config.Yaw);
    public void AnimateRotation(double pitch, double yaw)
    {
        var d = TimeSpan.FromSeconds(1);
        _pitRot.BeginAnimation(AxisAngleRotation3D.AngleProperty, new DoubleAnimation(pitch, d));
        _yawRot.BeginAnimation(AxisAngleRotation3D.AngleProperty, new DoubleAnimation(yaw, d));
    }
}

public record struct CamPosConfig(double Pitch, double Yaw);