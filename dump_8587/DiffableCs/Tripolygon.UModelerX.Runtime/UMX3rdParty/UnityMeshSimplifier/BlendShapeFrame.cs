namespace UMX3rdParty.UnityMeshSimplifier;

public struct BlendShapeFrame
{
	public float FrameWeight; //Field offset: 0x0
	public Vector3[] DeltaVertices; //Field offset: 0x8
	public Vector3[] DeltaNormals; //Field offset: 0x10
	public Vector3[] DeltaTangents; //Field offset: 0x18

	public BlendShapeFrame(float frameWeight, Vector3[] deltaVertices, Vector3[] deltaNormals, Vector3[] deltaTangents) { }

}

