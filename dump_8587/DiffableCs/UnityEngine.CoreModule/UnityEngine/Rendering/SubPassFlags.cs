namespace UnityEngine.Rendering;

[Flags]
public enum SubPassFlags : int
{
	None = 0,
	ReadOnlyDepth = 2,
	ReadOnlyStencil = 4,
	ReadOnlyDepthStencil = 6,
	UseShadingRateImage = 8,
	TileProperties = 16,
	MultiviewRenderRegionsCompatible = 32,
}

