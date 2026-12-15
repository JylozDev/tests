namespace UnityEngine.Rendering.Sampling;

internal static class SobolData
{
	public const uint SobolDims = 1024; //Field offset: 0x0
	public const uint SobolSize = 52; //Field offset: 0x0
	public static readonly UInt32[] SobolMatrices; //Field offset: 0x0

	private static SobolData() { }

}

