namespace Utils.Builder.Content.Water.Scripts.Data;

public struct WaterQualityPreset : IEquatable<WaterQualityPreset>
{
	public int MaxQuadTreeDeepness; //Field offset: 0x0
	public bool UseMaterialWithoutVertexMovement; //Field offset: 0x4
	public WaterShaderQuality WaterShaderQuality; //Field offset: 0x8

	public override bool Equals(WaterQualityPreset other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(WaterQualityPreset item0, WaterQualityPreset item1) { }

	public static bool op_Inequality(WaterQualityPreset item0, WaterQualityPreset item1) { }

}

