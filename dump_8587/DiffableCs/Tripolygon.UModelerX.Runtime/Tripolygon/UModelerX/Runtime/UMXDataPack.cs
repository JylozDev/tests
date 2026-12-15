namespace Tripolygon.UModelerX.Runtime;

[MessagePackObject(False)]
public struct UMXDataPack
{
	[Key(0)]
	public UModelerXEditableMeshDataPack modelerXEditableMeshDataPack; //Field offset: 0x0

	public void Deserialize(ref UModelerXEditableMesh modelerMesh) { }

	public void Serialize(UModelerXEditableMesh modelerMesh) { }

}

