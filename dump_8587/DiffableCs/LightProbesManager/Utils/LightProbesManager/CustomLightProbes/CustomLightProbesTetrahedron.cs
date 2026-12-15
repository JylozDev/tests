namespace Utils.LightProbesManager.CustomLightProbes;

public struct CustomLightProbesTetrahedron : IEquatable<CustomLightProbesTetrahedron>
{
	public int4 PositionIndices; //Field offset: 0x0
	public int4 Neighbors; //Field offset: 0x10
	public float3x4 Matrix; //Field offset: 0x20

	public CustomLightProbesTetrahedron(int4 positionIndices, float3x4 matrix) { }

	public override bool Equals(CustomLightProbesTetrahedron other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

}

