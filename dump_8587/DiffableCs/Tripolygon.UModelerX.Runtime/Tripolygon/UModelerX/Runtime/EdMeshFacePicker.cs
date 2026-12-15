namespace Tripolygon.UModelerX.Runtime;

public class EdMeshFacePicker
{
	private static EdMeshFacePicker facePicker; //Field offset: 0x0
	private static int maxGroupCount; //Field offset: 0x8
	private EdBuildVersion buildVersion; //Field offset: 0x10
	private ComputeShader shader; //Field offset: 0x38
	private ComputeBuffer vertexBuffer; //Field offset: 0x40
	private ComputeBuffer trianglesBuffer; //Field offset: 0x48
	private ComputeBuffer extraBuffer; //Field offset: 0x50
	private ComputeBuffer resultBuffer; //Field offset: 0x58
	private ComputeBuffer resultCountBuffer; //Field offset: 0x60
	private int _kernel; //Field offset: 0x68
	private int dispatchCount; //Field offset: 0x6C

	public static EdMeshFacePicker Current
	{
		 get { } //Length: 219
	}

	private static EdMeshFacePicker() { }

	public EdMeshFacePicker() { }

	public void Dispose() { }

	public static EdMeshFacePicker get_Current() { }

	public Int32[] Pick(Camera camera, Matrix4x4 localToWorldMatrix, Rect rect, bool backfaceSelect) { }

	public void Setup(IElemPickerMethods pickerMethods) { }

}

