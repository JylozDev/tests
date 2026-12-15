namespace Tripolygon.UModelerX.Runtime;

[Union(0, typeof(UModelerXEditableMeshDataPack))]
[Union(1, typeof(UModelerXEditableMeshDataPack))]
public interface UModelerXEditableMeshDataPack
{

	public void Deserialize(ref UModelerXEditableMesh modelerMesh) { }

	public void Serialize(UModelerXEditableMesh modelerMesh) { }

}

