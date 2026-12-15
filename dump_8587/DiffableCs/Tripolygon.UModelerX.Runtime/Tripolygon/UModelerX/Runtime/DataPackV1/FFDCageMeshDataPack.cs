namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct FFDCageMeshDataPack
{
	[Key(0)]
	public EdMeshDataPack edMesh; //Field offset: 0x0

	public void Deserialize(FFDCageMesh cageMesh) { }

	public void Serialize(FFDCageMesh cageMesh) { }

}

