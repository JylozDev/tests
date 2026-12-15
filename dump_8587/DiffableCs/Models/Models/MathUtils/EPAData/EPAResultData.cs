namespace Models.MathUtils.EPAData;

public struct EPAResultData
{
	public float FaceNormalX; //Field offset: 0x0
	public float FaceNormalY; //Field offset: 0x4
	public float FaceNormalZ; //Field offset: 0x8
	public float FaceDistance; //Field offset: 0xC
	public NativeArray<EPAPolytopeVertex> FaceVertices; //Field offset: 0x10

	public void Dispose() { }

}

