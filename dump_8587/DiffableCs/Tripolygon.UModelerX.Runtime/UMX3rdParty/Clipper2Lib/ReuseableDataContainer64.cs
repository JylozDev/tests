namespace UMX3rdParty.Clipper2Lib;

[Nullable(0)]
[NullableContext(1)]
public class ReuseableDataContainer64
{
	internal readonly List<LocalMinima> _minimaList; //Field offset: 0x10
	internal readonly List<Vertex> _vertexList; //Field offset: 0x18

	public ReuseableDataContainer64() { }

	public void AddPaths(Paths64 paths, PathType pt, bool isOpen) { }

	public void Clear() { }

}

