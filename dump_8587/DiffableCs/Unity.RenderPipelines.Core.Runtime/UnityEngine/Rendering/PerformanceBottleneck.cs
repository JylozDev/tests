namespace UnityEngine.Rendering;

internal enum PerformanceBottleneck : int
{
	Indeterminate = 0,
	PresentLimited = 1,
	CPU = 2,
	GPU = 3,
	Balanced = 4,
}

