namespace UMX3rdParty.Clipper2Lib;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class ClipperEngine
{

	internal static void AddLocMin(Vertex vert, PathType polytype, bool isOpen, List<LocalMinima> minimaList) { }

	internal static void AddPathsToVertexList(Paths64 paths, PathType polytype, bool isOpen, List<LocalMinima> minimaList, List<Vertex> vertexList) { }

	[Extension]
	internal static void EnsureCapacity(List<T> list, int minCapacity) { }

}

