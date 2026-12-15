namespace UMX3rdParty.Clipper2Lib;

[Nullable(0)]
[NullableContext(1)]
public class Minkowski
{

	public Minkowski() { }

	public static Paths64 Diff(Path64 pattern, Path64 path, bool isClosed) { }

	public static PathsD Diff(PathD pattern, PathD path, bool isClosed, int decimalPlaces = 2) { }

	private static Paths64 MinkowskiInternal(Path64 pattern, Path64 path, bool isSum, bool isClosed) { }

	public static Paths64 Sum(Path64 pattern, Path64 path, bool isClosed) { }

	public static PathsD Sum(PathD pattern, PathD path, bool isClosed, int decimalPlaces = 2) { }

}

