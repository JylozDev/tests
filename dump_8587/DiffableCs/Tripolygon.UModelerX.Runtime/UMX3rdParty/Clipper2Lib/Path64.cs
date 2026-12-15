namespace UMX3rdParty.Clipper2Lib;

[Nullable(0)]
[NullableContext(1)]
public class Path64 : List<Point64>
{

	public Path64() { }

	public Path64(int capacity = 0) { }

	public Path64(IEnumerable<Point64> path) { }

	public virtual string ToString() { }

}

