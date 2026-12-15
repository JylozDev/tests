namespace Tripolygon.UModelerX.Runtime;

public class EdMeshSoftSelection
{
	internal struct Result
	{
		public int id; //Field offset: 0x0
		public float distance; //Field offset: 0x4

	}

	private static EdMeshSoftSelection softSelection; //Field offset: 0x0
	private static int maxGroupCount; //Field offset: 0x8
	private ComputeShader shader; //Field offset: 0x10
	private ComputeBuffer vertexBuffer; //Field offset: 0x18
	private ComputeBuffer selectVertexIDsBuffer; //Field offset: 0x20
	private ComputeBuffer resultBuffer; //Field offset: 0x28
	private ComputeBuffer resultCountBuffer; //Field offset: 0x30
	private int _kernel; //Field offset: 0x38
	private int dispatchCount; //Field offset: 0x3C

	public static EdMeshSoftSelection Current
	{
		 get { } //Length: 219
	}

	private static EdMeshSoftSelection() { }

	public EdMeshSoftSelection() { }

	public void Dispose() { }

	public static EdMeshSoftSelection get_Current() { }

	public void Pick(Dictionary<Int32, Single> softSelectionWeightVertexIDs, AnimationCurve softSelectionCurve, float selectionRange) { }

	public void Setup(Vector3[] vertex, Int32[] selectVertexIDs) { }

}

