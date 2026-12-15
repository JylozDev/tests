namespace Tripolygon.UModelerX.Runtime;

[Flags]
public enum EdEdgeHint : byte
{
	None = 0,
	Positions = 1,
	Indices = 64,
	All = 255,
}

