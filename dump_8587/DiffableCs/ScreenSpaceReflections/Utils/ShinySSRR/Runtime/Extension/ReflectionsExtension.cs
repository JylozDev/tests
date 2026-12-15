namespace Utils.ShinySSRR.Runtime.Extension;

public class ReflectionsExtension
{
	private const string EnableDoubleRenderers = "ENABLE_DOUBLE_RENDERERS_REFLECTION"; //Field offset: 0x0
	private const string EnableMetallicFromSmoothnessTexture = "ENABLE_METALLIC_FROM_SMOOTHNESS_TEXTURE"; //Field offset: 0x0
	private static readonly int SmoothnessChannelMaskProperty; //Field offset: 0x0
	private static readonly int MetallicChannelMaskProperty; //Field offset: 0x4
	[Tooltip("Enabled for horizontal surfaces where car can ride, so its reflection is created using double geometry.")]
	public bool DoubleRenderersReflectionEnabled; //Field offset: 0x10
	[Tooltip("Set 1 to the channel where combined texture contains smoothness data.")]
	public Vector4 SmoothnessChannelMask; //Field offset: 0x14
	[Tooltip("Enable when metallic and smoothness are in the same texture instead of single metallic value.")]
	public bool MetallicFromSmoothnessMap; //Field offset: 0x24
	[Tooltip("Set 1 to the channel where combined texture contains metallic data.")]
	public Vector4 MetallicChannelMask; //Field offset: 0x28
	public List<Renderer> ListOfRenderers; //Field offset: 0x38
	public List<ReflectionMaterialProperty> AdditionalReflectionMaterialProperties; //Field offset: 0x40
	public List<ReflectionMaterialKeyword> AdditionalReflectionMaterialKeywords; //Field offset: 0x48

	private static ReflectionsExtension() { }

	public ReflectionsExtension() { }

	public void RefreshListRenderers(Reflections reflections, List<Renderer> resultRenderers) { }

	public void UpdateMaterial(Material originalMaterial, Material reflectionMaterial) { }

}

