namespace UnityEngine.AdaptivePerformance;

[Flags]
public enum ScalerTarget : int
{
	CPU = 1,
	GPU = 2,
	FillRate = 4,
}

