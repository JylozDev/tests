namespace Tripolygon.UModelerX.Runtime;

public class RemoveDuplicatesMeshShelfCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
{
	private List<Int32> duplicateFaceIDs; //Field offset: 0x68
	private Dictionary<Int32, Int32> duplicateToKeptEdge; //Field offset: 0x70

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public RemoveDuplicatesMeshShelfCommand() { }

	private static string BuildCanonicalSignature(List<String> elements, StringBuilder sb) { }

	private static Dictionary<Int32, Int32> FindDuplicateEdgePairs(EdMesh edMesh) { }

	private static List<Int32> FindDuplicateFaceIDs(EdMesh edMesh) { }

	public virtual EdBuildHint get_BuildHint() { }

	private static void MoveLoopToEdge(EdMesh edMesh, int loopID, EdEdgeHelper dupEdge, int newEdgeID) { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.CreateElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.InitailizeShelf() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.KillElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.ModifyElement() { }

}

