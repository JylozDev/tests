namespace Utils.ShinySSRR.Runtime.Extension;

public class ShinyScreenSpaceRaytracedReflectionsExtension
{
	private static readonly int DoubleRenderersDistanceComparisonOffset; //Field offset: 0x0
	[Tooltip("Offset that allows to select double renderers reflections over real reflection.")]
	public FloatParameter DoubleRenderersDistanceComparisonOffsetParam; //Field offset: 0x10

	private static ShinyScreenSpaceRaytracedReflectionsExtension() { }

	public ShinyScreenSpaceRaytracedReflectionsExtension() { }

	public void SetGlobalSettings() { }

}

