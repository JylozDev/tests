namespace UnityEngine.Rendering;

[Flags]
internal enum VisibleLightFlags : int
{
	IntersectsNearPlane = 1,
	IntersectsFarPlane = 2,
	ForcedVisible = 4,
}

