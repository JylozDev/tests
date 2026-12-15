namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct SourceMeshDataPack
{
	[Key(0)]
	public EdMeshDataPack edMesh; //Field offset: 0x0
	[Key(1)]
	public string lastOperatedBuildVersion; //Field offset: 0x130
	[Key(2)]
	public bool enableRiggingData; //Field offset: 0x138
	[Key(3)]
	public RiggingDataPack riggingData; //Field offset: 0x140

	internal void Deserialize(SourceMesh sourceMesh) { }

	public void Serialize(SourceMesh sourceMesh) { }

}

