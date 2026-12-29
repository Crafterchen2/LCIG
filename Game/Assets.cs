using System.Windows.Media.Imaging;
using Engine;
using Game.ViewModels;

namespace Game;

internal class Asset(Dictionary<Type, IResourceId<object>> data)
{
    private const string FallbackUriStart = "pack://application:,,,/Fallbacks/";
    
    private static readonly Dictionary<Type, IResourceId<object>> Fallbacks = new Dictionary<Type, IResourceId<object>>()
    {
        [typeof(object)] = new UniversalResourceId<object>(new Uri("EmptyObject", UriKind.Relative), new object()),
        [typeof(string)] = new UniversalResourceId<string>(new Uri("EmptyString", UriKind.Relative), ""),
        [typeof(BitmapImage)] = new ImgResource(new Uri(FallbackUriStart + "MissingImage.png"))
    };
    
    public Asset(Type t, IResourceId<object> res) : this(new Dictionary<Type, IResourceId<object>>
    {
        [t] = res
    }) { }

    public T GetData<T>() where T : class
    {
        try
        {
            var success = data.TryGetValue(typeof(T), out var found);
            if (success && found is IResourceId<T> res) return res.Value;
            throw new Exception();
        }
        catch (Exception dataEx)
        {
            try
            {
                Console.WriteLine($"Regular data loading failed: {dataEx.Message}\n{dataEx.StackTrace}");
                var success = Fallbacks.TryGetValue(typeof(T), out var found);
                if (success && found is IResourceId<T> fallback) return fallback.Value;
                throw new Exception();
            }
            catch (Exception fallbackEx)
            {
                GameState.CrashMsg = $"Failed to get resource of type {typeof(T)}.\n{fallbackEx.Message}";
                return null!;
                /*
                 * Why null?
                 * If this catch is reached, no fallback was registered for the given type.
                 * This is bad.
                 * Very bad.
                 * We return null here for a few reasons:
                 * 1. We have to return something or throw. setting a CrashMessage doesn't shut down immediately.
                 * 2. Throwing guarantees that there will be an exception thrown, causing an actual uncontrolled crash
                 *    instead of a controlled shutdown.
                 * 3. If the callee can't handle a null value (they don't have to according to the signature), then they
                 *    will throw an application crashing exception for us.
                 * 4. If the callee _can_ handle a null value (e.g. setting an image for a background or similar), then
                 *    no exception will be thrown and the application will shut down gracefully. This happens likely enough
                 *    to warrant this behavior.
                 *
                 * Why not return T? ?
                 * That's why the Fallback system exists. In _Theory_, any type could be requested, and we can't have a
                 * fallback for every type. In _Practice_, we know exactly what types are requested and only need to specify
                 * these fallbacks. In other words: In _Theory_, this catch is 100% required; In _Practice_ this is dead
                 * code.
                 *
                 * How should callees act?
                 * They should act as if this method returns a non-null value all the time. They don't have to write in a
                 * defensive way.
                 */
            }
        }
    }
}

internal static class Assets
{
    public static readonly Asset Void = new(typeof(object), new VoidResourceId<object>());
    public static class Maze
    {
        public static readonly Asset Entry = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Rooms.Entry)));
        public static readonly Asset Exit = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Rooms.DeadEnd)));
        public static readonly Asset Blocker = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Rooms.Blocker)));
        public static class Door
        {
            public static readonly Asset Tile = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Rooms.Empty)));
            public static readonly Asset Open = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Door.Open)));
            public static readonly Asset Closed = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Door.Closed)));
        }
        public static class Activator
        {
            public static readonly Asset Open = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Rooms.Empty)));
            public static readonly Asset Closed = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Rooms.DeadEnd)));
            public static readonly Asset On = new(typeof(BitmapImage), new VoidResourceId<BitmapImage>());
            public static readonly Asset Off = new(typeof(BitmapImage), new VoidResourceId<BitmapImage>());
        }
        public static class Booster
        {
            public static readonly Asset Open = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Rooms.Empty)));
            public static readonly Asset Closed = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Rooms.DeadEnd)));
        }
        public static class Map
        {
            public static readonly Asset Open = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Rooms.Empty)));
            public static readonly Asset Closed = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Rooms.DeadEnd)));
        }
        public static class Encounter
        {
            public static readonly Asset Tile = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Rooms.Empty)));
        }
        public static class Corridor
        {
            public static readonly Asset BBR = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Corridors.BBR)));
            public static readonly Asset BFB = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Corridors.BFB)));
            public static readonly Asset BFR = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Corridors.BFR)));
            public static readonly Asset LBB = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Corridors.LBB)));
            public static readonly Asset LBR = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Corridors.LBR)));
            public static readonly Asset LFB = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Corridors.LFB)));
            public static readonly Asset LFR = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Corridors.LFR)));
        }
    }
    public static class Arrows
    {
        public static readonly Asset North = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Arrows.North)));
        public static readonly Asset East = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Arrows.East)));
        public static readonly Asset South = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Arrows.South)));
        public static readonly Asset West = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Arrows.West)));
        public static readonly Asset Forward = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Arrows.Forward)));
        public static readonly Asset Right = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Arrows.Right)));
        public static readonly Asset Backward = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Arrows.Backward)));
        public static readonly Asset Left = new(typeof(BitmapImage), new ImgResource(new Uri(Paths.Textures.Arrows.Left)));
        
        public static Asset FromDirection(Direction dir) => dir switch
        {
            Direction.North => North,
            Direction.East => East,
            Direction.South => South,
            Direction.West => West,
            Direction.Forward => Forward,
            Direction.Right => Right,
            Direction.Backward => Backward,
            Direction.Left => Left,
            _ => throw new ArgumentOutOfRangeException(nameof(dir))
        };
    }
}

internal static class Paths
{
    private static readonly string Path = New(AppDomain.CurrentDomain.BaseDirectory, "Assets");

    public static class Textures
    {
        private static readonly string Path = Paths.Path;
        public static class Rooms
        {
            private static readonly string Path = New(Textures.Path, "Rooms");

            public static readonly string Entry = New(Path, "Entry.png");
            public static readonly string DeadEnd = New(Path, "Blank", "DeadEnd.png");
            public static readonly string Blocker = New(Path, "Blocker.png");
            public static readonly string Empty = New(Path, "Blank", "Open.png");
        }

        public static class Corridors
        {
            private static readonly string Path = New(Textures.Path, "Corridors");

            public static readonly string BBR = New(Path, "BBR.png");
            public static readonly string BFB = New(Path, "BFB.png");
            public static readonly string BFR = New(Path, "BFR.png");
            public static readonly string LBB = New(Path, "LBB.png");
            public static readonly string LBR = New(Path, "LBR.png");
            public static readonly string LFB = New(Path, "LFB.png");
            public static readonly string LFR = New(Path, "LFR.png");
        }
        
        public static class Arrows
        {
            private static readonly string Path = New(Textures.Path, "Sprites", "Arrows");

            public static readonly string North = New(Path, "North.png");
            public static readonly string East = New(Path, "East.png");
            public static readonly string South = New(Path, "South.png");
            public static readonly string West = New(Path, "West.png");
            public static readonly string Forward = New(Path, "North.png");
            public static readonly string Right = New(Path, "Right.png");
            public static readonly string Backward = New(Path, "Return.png");
            public static readonly string Left = New(Path, "Left.png");
        }
        
        public static class Door
        {
            private static readonly string Path = New(Textures.Path, "Sprites", "Door");

            public static readonly string Open = New(Path, "Open.png");
            public static readonly string Closed = New(Path, "Closed.png");
        }
    }

    private static string New(string? parent, string child)
    {
        return parent is null ? child : System.IO.Path.Combine(parent, child);
    }

    private static string New(string? parent, params ReadOnlySpan<string> children)
    {
        return New(parent, System.IO.Path.Combine(children));
    }
}