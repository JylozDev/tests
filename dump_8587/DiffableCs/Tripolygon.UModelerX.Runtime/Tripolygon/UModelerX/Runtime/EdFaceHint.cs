namespace Tripolygon.UModelerX.Runtime;

[Flags]
public enum EdFaceHint : byte
{
	None = 0,
	Plane = 1,
	BoundBox = 2,
	Triangles = 4,
	UVIsland = 8,
	UVBoundBox = 16,
	All = 255,
}

