namespace Utils.ReflectionProbes;

public struct ReflectionProbeShaderData
{
	public Texture Cubemap; //Field offset: 0x0
	public Vector4 PositionWS; //Field offset: 0x8
	public Vector4 Rotation; //Field offset: 0x18
	public Vector4 BoxMin; //Field offset: 0x28
	public Vector4 BoxMax; //Field offset: 0x38

	public static ReflectionProbeShaderData CreateWithEmptyTexture() { }

	public static ReflectionProbeShaderData From(ReflectionProbe reflectionProbe) { }

	public static ReflectionProbeShaderData From(Cubemap cubemap, float intensity) { }

	public static Texture2D GetEmptyCubemap() { }

}

