namespace Tripolygon.UModelerX.Runtime;

[AddComponentMenu(null)]
internal class UModelerXEditableMeshCache : MonoBehaviour
{
	public UModelerXEditableMesh[] items; //Field offset: 0x20
	public List<SourceMesh> sourceMeshes; //Field offset: 0x28
	public UModelerXHotspot lastHotspotLayout; //Field offset: 0x30

	public UModelerXEditableMeshCache() { }

	public void Backup(HashSet<UModelerXEditableMesh> objs, UModelerXHotspot hotspotLayout) { }

	public static UModelerXEditableMeshCache Create() { }

	public void Dispose() { }

	public void Restore(HashSet<UModelerXEditableMesh> objs, ref UModelerXHotspot activeLayout) { }

}

