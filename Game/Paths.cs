using System.Windows.Media.Imaging;

namespace Game;

internal interface IResourceId<out T> where T : class
{
    public Uri Uri { get; }
    public T Value { get; }
}

internal class UniversalResourceId<T>(Uri uri, T value) : IResourceId<T> where T : class
{
    public Uri Uri => uri;
    public T Value => value;
}

internal class VoidResourceId<T>(Uri? uri = null) : IResourceId<T> where T : class
{
    public Uri Uri => uri ?? throw new Exception($"This {nameof(VoidResourceId<>)} has no Uri.");
    public T Value => throw new Exception($"{nameof(VoidResourceId<>)} cannot provide a Value.");
}

internal abstract class LazyResourceId<T> : IResourceId<T> where T : class
{
    public T Value => Lazy.Value;
    public Lazy<T> Lazy { get; }
    public Uri Uri { get; }
    
    public LazyResourceId(Uri uri)
    {
        Uri = uri;
        Lazy = new Lazy<T>(Load);
    }
    
    protected abstract T Load();
}

internal class ImgResource(Uri uri) : LazyResourceId<BitmapImage>(uri)
{
    protected override BitmapImage Load()
    {
        var rv = new BitmapImage(Uri);
        if (rv.CanFreeze) rv.Freeze();
        return rv;
    }
}