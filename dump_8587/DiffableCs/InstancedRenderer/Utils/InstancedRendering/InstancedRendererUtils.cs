namespace Utils.InstancedRendering;

public static class InstancedRendererUtils
{
	public static readonly int LodDebugColor; //Field offset: 0x0
	public static readonly int ZTest; //Field offset: 0x4
	public static readonly int ZWrite; //Field offset: 0x8

	private static InstancedRendererUtils() { }

	public static Material CreateDepthPrePassMaterial(Material source, Shader depthPrePassShader) { }

	public static Bounds Encapsulate(Bounds bounds, Bounds other) { }

	public static Color GetLodDebugColor(int lodIndex, bool isDebugLodsEnabled) { }

}

