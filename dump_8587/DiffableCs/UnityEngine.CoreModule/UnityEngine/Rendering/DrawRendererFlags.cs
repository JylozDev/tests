namespace UnityEngine.Rendering;

[Flags]
internal enum DrawRendererFlags : int
{
	None = 0,
	EnableDynamicBatching = 1,
	EnableInstancing = 2,
}

