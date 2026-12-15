namespace Utils.InstancedRendering.Indirect;

public struct InstancedMeshProperties
{
	public InstancedIndirectPackedMatrix ObjectToWorldPacked; //Field offset: 0x0
	public Vector4 Color; //Field offset: 0x30

	public InstancedMeshProperties(float4x4 trs, Color32 color) { }

	public static int Size() { }

}

