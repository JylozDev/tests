namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct EdMeshDataPack
{
	[Key(0)]
	public EdVertexPoolDataPack vertexPool; //Field offset: 0x0
	[Key(1)]
	public EdEdgePoolDataPack edgePool; //Field offset: 0x30
	[Key(2)]
	public EdLoopPoolDataPack loopPool; //Field offset: 0x70
	[Key(3)]
	public EdFacePoolDataPack facePool; //Field offset: 0xB8
	[Key(4)]
	public EdFaceHolePoolDataPack faceHolePool; //Field offset: 0xE0
	[Key(5)]
	public EdUVPoolDataPack uvPool; //Field offset: 0x100
	[Key(6)]
	public EdNormalPoolDataPack normalPool; //Field offset: 0x110
	[Key(7)]
	public string buildVersion; //Field offset: 0x120

	internal void Deserialize(EdMesh edMesh) { }

	public void Serialize(EdMesh edMesh) { }

}

