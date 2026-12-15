namespace Utils.MeshTransformationTool;

public struct MeshResult
{
	internal enum Result : int
	{
		Completed = 0,
		Cancelled = 1,
	}

	public Mesh Mesh; //Field offset: 0x0
	public Result OperationResult; //Field offset: 0x8

	public static MeshResult Cancelled
	{
		 get { } //Length: 38
	}

	public static MeshResult Completed(Mesh mesh) { }

	public static MeshResult get_Cancelled() { }

}

