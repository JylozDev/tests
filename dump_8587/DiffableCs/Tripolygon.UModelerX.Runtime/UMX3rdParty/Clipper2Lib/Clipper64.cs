namespace UMX3rdParty.Clipper2Lib;

[Nullable(0)]
[NullableContext(1)]
public class Clipper64 : ClipperBase
{

	public Clipper64() { }

	public void AddClip(Paths64 paths) { }

	public void AddOpenSubject(Paths64 paths) { }

	internal void AddPath(Path64 path, PathType polytype, bool isOpen = false) { }

	internal void AddPaths(Paths64 paths, PathType polytype, bool isOpen = false) { }

	public void AddReuseableData(ReuseableDataContainer64 reuseableData) { }

	public void AddSubject(Paths64 paths) { }

	public bool Execute(ClipType clipType, FillRule fillRule, Paths64 solutionClosed, Paths64 solutionOpen) { }

	public bool Execute(ClipType clipType, FillRule fillRule, Paths64 solutionClosed) { }

	public bool Execute(ClipType clipType, FillRule fillRule, PolyTree64 polytree, Paths64 openPaths) { }

	public bool Execute(ClipType clipType, FillRule fillRule, PolyTree64 polytree) { }

}

