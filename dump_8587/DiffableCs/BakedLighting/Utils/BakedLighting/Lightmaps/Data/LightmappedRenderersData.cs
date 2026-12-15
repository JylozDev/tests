namespace Utils.BakedLighting.Lightmaps.Data;

public class LightmappedRenderersData
{
	public List<MeshRenderer> Renderers; //Field offset: 0x10
	public List<Int32> LightmapIndex; //Field offset: 0x18
	public List<Vector4> LightmapScaleOffset; //Field offset: 0x20
	public List<Texture2D> LightmapsColor; //Field offset: 0x28
	public List<Texture2D> LightmapsDirection; //Field offset: 0x30
	public List<Texture2D> LightmapsShadow; //Field offset: 0x38

	public LightmappedRenderersData(List<MeshRenderer> renderers, List<Int32> lightmapIndex, List<Vector4> lightmapScaleOffset, List<Texture2D> lightmapsColor, List<Texture2D> lightmapsDirection, List<Texture2D> lightmapsShadow) { }

	public void Apply() { }

	private static bool IsNullLightMap(LightmapData lightmapData) { }

	private static bool IsSameTextures(Texture2D first, Texture2D second) { }

}

