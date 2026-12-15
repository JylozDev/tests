namespace Tripolygon.UModelerX.Runtime;

public class EdMeshUVFacePicker
{
	private static EdMeshUVFacePicker uvFacePicker; //Field offset: 0x0
	private static int maxGroupCount; //Field offset: 0x8
	private ComputeShader shader; //Field offset: 0x10
	private ComputeBuffer vertexBuffer; //Field offset: 0x18
	private ComputeBuffer trianglesBuffer; //Field offset: 0x20
	private ComputeBuffer resultBuffer; //Field offset: 0x28
	private ComputeBuffer resultCountBuffer; //Field offset: 0x30
	private int _kernel; //Field offset: 0x38
	private int dispatchCount; //Field offset: 0x3C

	public static EdMeshUVFacePicker Current
	{
		 get { } //Length: 404
	}

	private static EdMeshUVFacePicker() { }

	public EdMeshUVFacePicker() { }

	public void Dispose() { }

	public static EdMeshUVFacePicker get_Current() { }

	public Int32[] Pick(Rect rect) { }

	public void Setup(Mesh mesh) { }

}

