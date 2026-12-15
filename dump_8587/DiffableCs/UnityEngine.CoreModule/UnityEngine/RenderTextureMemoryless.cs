namespace UnityEngine;

[Flags]
public enum RenderTextureMemoryless : int
{
	None = 0,
	Color = 1,
	Depth = 2,
	MSAA = 4,
}

