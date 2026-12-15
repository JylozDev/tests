//Type is in global namespace

internal struct VertexDictionary
{
	private static Dictionary<Vector3, Int32> m_VertexDictionary; //Field offset: 0x0

	private static VertexDictionary() { }

	public NativeArray<Int32> GetIndexRemap(NativeArray<Vector3> vertices, NativeArray<Int32> indices) { }

}

