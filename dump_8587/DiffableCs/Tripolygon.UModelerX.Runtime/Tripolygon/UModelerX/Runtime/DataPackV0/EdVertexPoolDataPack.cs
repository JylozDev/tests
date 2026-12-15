namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct EdVertexPoolDataPack
{
	[Key(0)]
	public Int32[] edge; //Field offset: 0x0
	[Key(1)]
	public EEdRenderableFlag[] renderableFlags; //Field offset: 0x8
	[Key(2)]
	public Vector3[] positions; //Field offset: 0x10
	[Key(3)]
	public Color32[] colors; //Field offset: 0x18
	[Key(4)]
	public BoneWeightDataPack[] boneWeights; //Field offset: 0x20
	[Key(5)]
	public EActivateBuffer activateBuffer; //Field offset: 0x28

	internal void Deserialize(EdVertexPool vertexPool) { }

	public void Serialize(EdVertexPool vertexPool) { }

}

