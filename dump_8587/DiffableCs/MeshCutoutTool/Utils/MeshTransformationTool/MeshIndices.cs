namespace Utils.MeshTransformationTool;

public struct MeshIndices
{
	public const int ShortStride = 1; //Field offset: 0x0
	public const int IntStride = 2; //Field offset: 0x0
	public const int ShortMask = 65535; //Field offset: 0x0
	public const int IntMask = -1; //Field offset: 0x0
	public NativeArray<UInt16> IndicesData; //Field offset: 0x0
	public int Stride; //Field offset: 0x10
	public int Mask; //Field offset: 0x14

	public int Get(int atIndex) { }

	public void Set(int atIndex, int index) { }

}

