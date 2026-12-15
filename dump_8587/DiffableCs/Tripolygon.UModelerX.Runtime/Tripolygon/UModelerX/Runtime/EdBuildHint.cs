namespace Tripolygon.UModelerX.Runtime;

[Flags]
public enum EdBuildHint : byte
{
	None = 0,
	Positions = 1,
	UVs = 2,
	Materials = 8,
	Weight = 16,
	Colors = 32,
	Indices = 64,
	Transform = 128,
	MeshAll = 51,
	All = 255,
}

