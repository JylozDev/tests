namespace Tripolygon.UModelerX.Runtime;

public class ElementSelectionImpl
{

	public ElementSelectionImpl() { }

	public static List<Int32> ExecuteIsolateEdgeSelect(EdMesh edMesh, EdElemSelection elemSelection) { }

	public static List<Int32> ExecuteIsolateEdgeSelect(EdMesh edMesh, ICollection<Int32> isolateSelectedEdgeIDs) { }

	public static List<Int32> ExecuteIsolateFaceSelect(EdMesh edMesh, EdElemSelection elemSelection) { }

	public static List<Int32> ExecuteIsolateFaceSelect(EdMesh edMesh, HashSet<Int32> isolateSelectedFaceIDs) { }

	public static List<Int32> ExecuteIsolateVertexSelect(EdMesh edMesh, EdElemSelection elemSelection) { }

	public static List<Int32> ExecuteIsolateVertexSelect(EdMesh edMesh, ICollection<Int32> isolateSelectedVertexIDs) { }

}

