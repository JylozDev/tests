namespace Tripolygon.UModelerX.Runtime;

public class EdMeshEdgePicker
{
	private static EdMeshEdgePicker edgePicker; //Field offset: 0x0
	private static int maxGroupCount; //Field offset: 0x8
	private ComputeShader shader; //Field offset: 0x10
	private ComputeBuffer vertexBuffer; //Field offset: 0x18
	private ComputeBuffer resultBuffer; //Field offset: 0x20
	private ComputeBuffer resultCountBuffer; //Field offset: 0x28
	private int _kernel; //Field offset: 0x30
	private int dispatchCount; //Field offset: 0x34

	public static EdMeshEdgePicker Current
	{
		 get { } //Length: 219
	}

	private static EdMeshEdgePicker() { }

	public EdMeshEdgePicker() { }

	public void Dispose() { }

	public static EdMeshEdgePicker get_Current() { }

	public Int32[] Pick(Camera camera, Matrix4x4 localToWorldMatrix, Rect rect) { }

	public void Setup(Vector3[] vertex) { }

}

