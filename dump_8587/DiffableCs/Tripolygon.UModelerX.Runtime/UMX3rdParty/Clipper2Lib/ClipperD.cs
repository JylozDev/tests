namespace UMX3rdParty.Clipper2Lib;

[Nullable(0)]
[NullableContext(1)]
public class ClipperD : ClipperBase
{
	private readonly string precision_range_error; //Field offset: 0x78
	private readonly double _scale; //Field offset: 0x80
	private readonly double _invScale; //Field offset: 0x88

	public ClipperD(int roundingDecimalPrecision = 2) { }

	public void AddClip(PathD path) { }

	public void AddClip(PathsD paths) { }

	public void AddOpenSubject(PathD path) { }

	public void AddOpenSubject(PathsD paths) { }

	public void AddPath(PathD path, PathType polytype, bool isOpen = false) { }

	public void AddPaths(PathsD paths, PathType polytype, bool isOpen = false) { }

	public void AddSubject(PathD path) { }

	public void AddSubject(PathsD paths) { }

	public bool Execute(ClipType clipType, FillRule fillRule, PathsD solutionClosed, PathsD solutionOpen) { }

	public bool Execute(ClipType clipType, FillRule fillRule, PathsD solutionClosed) { }

	public bool Execute(ClipType clipType, FillRule fillRule, PolyTreeD polytree, PathsD openPaths) { }

	public bool Execute(ClipType clipType, FillRule fillRule, PolyTreeD polytree) { }

}

