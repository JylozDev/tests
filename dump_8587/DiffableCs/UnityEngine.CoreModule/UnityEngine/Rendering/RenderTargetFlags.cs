namespace UnityEngine.Rendering;

[Flags]
public enum RenderTargetFlags : int
{
	None = 0,
	ReadOnlyDepth = 1,
	ReadOnlyStencil = 2,
	ReadOnlyDepthStencil = 3,
}

