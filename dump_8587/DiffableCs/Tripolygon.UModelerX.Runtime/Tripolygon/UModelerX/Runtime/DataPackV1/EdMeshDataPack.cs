namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct EdMeshDataPack
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public UModelerXEditableMesh editableMesh; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal void <Deserialize>b__0() { }

	}

	[Key(0)]
	public EdVertexPoolDataPack vertexPool; //Field offset: 0x0
	[Key(1)]
	public EdEdgePoolDataPack edgePool; //Field offset: 0x30
	[Key(2)]
	public EdLoopPoolDataPack loopPool; //Field offset: 0x70
	[Key(3)]
	public EdFacePoolDataPack facePool; //Field offset: 0xC8
	[Key(4)]
	public EdFaceHolePoolDataPack faceHolePool; //Field offset: 0xF0
	[Key(5)]
	public EdUVPoolDataPack uvPool; //Field offset: 0x110
	[Key(7)]
	public string buildVersion; //Field offset: 0x120
	[Key(8)]
	public EdExtraPoolDataPack[] extraPool; //Field offset: 0x128

	internal void Deserialize(EdMesh edMesh, UModelerXEditableMesh editableMesh) { }

	public void Serialize(EdMesh edMesh) { }

}

