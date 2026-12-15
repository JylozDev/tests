namespace Tripolygon.UModelerX.Runtime;

[Flags]
public enum EdVertexHint : byte
{
	None = 0,
	Positions = 1,
	BoneWeight = 16,
	EdgeTopology = 64,
	All = 255,
}

