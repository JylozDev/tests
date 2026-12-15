namespace Utils.LightProbesManager;

[IsReadOnly]
public struct LightProbesTwoSidedData : IEquatable<LightProbesTwoSidedData>
{
	public readonly bool TwoSidedMode; //Field offset: 0x0
	public readonly float3 PlanePosition; //Field offset: 0x4
	public readonly float3 PlaneNormal; //Field offset: 0x10
	public readonly float BlendStart; //Field offset: 0x1C
	public readonly float BlendEnd; //Field offset: 0x20

	public LightProbesTwoSidedData(bool twoSidedMode, float3 planePosition, float3 planeNormal, float blendStart, float blendEnd) { }

	public override bool Equals(LightProbesTwoSidedData other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(LightProbesTwoSidedData left, LightProbesTwoSidedData right) { }

	public static bool op_Inequality(LightProbesTwoSidedData left, LightProbesTwoSidedData right) { }

}

