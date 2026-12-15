namespace Tripolygon.UModelerX.Runtime;

[Flags]
public enum BvhBuildHint : byte
{
	None = 0,
	Vertex = 1,
	Edge = 2,
	Face = 4,
	ALL = 7,
}

