namespace Tripolygon.UModelerX.Runtime;

[Flags]
public enum EdLoopHint : byte
{
	None = 0,
	Positions = 1,
	UVs = 2,
	Materials = 8,
	BoneWeight = 16,
	Colors = 32,
	Indices = 64,
	MeshAll = 51,
	All = 255,
}

