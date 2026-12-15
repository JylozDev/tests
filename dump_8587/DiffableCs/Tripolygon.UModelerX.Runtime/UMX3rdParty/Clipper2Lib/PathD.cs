namespace UMX3rdParty.Clipper2Lib;

[Nullable(0)]
[NullableContext(1)]
public class PathD : List<PointD>
{

	public PathD() { }

	public PathD(int capacity = 0) { }

	public PathD(IEnumerable<PointD> path) { }

	public string ToString(int precision = 2) { }

}

