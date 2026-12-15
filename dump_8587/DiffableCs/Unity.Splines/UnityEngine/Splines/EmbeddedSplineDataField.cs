namespace UnityEngine.Splines;

[Flags]
public enum EmbeddedSplineDataField : int
{
	Container = 1,
	SplineIndex = 2,
	Key = 4,
	Type = 8,
	All = 255,
}

