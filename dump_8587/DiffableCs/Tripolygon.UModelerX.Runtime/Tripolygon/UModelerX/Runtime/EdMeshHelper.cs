namespace Tripolygon.UModelerX.Runtime;

public struct EdMeshHelper
{
	private readonly EdMesh edMesh; //Field offset: 0x0

	public EdMeshHelper(EdMesh inEdMesh) { }

	public void FindAllLoops(Int32[] collectFaceIDs, out HashSet<Int32>& faceUpdateList, out List<Int32>& loopsList) { }

	public EdMesh GetEdMesh() { }

}

