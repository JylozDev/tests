namespace Models.MathUtils.EPAData;

public struct EPACacheData
{
	public NativeList<EPAPolytopeFace> Faces; //Field offset: 0x0
	public NativeList<EPAPolytopeVertex> Vertices; //Field offset: 0x8
	public NativeHashSet<ValueTuple`2<Int32, Int32>> Edges; //Field offset: 0x10

	public void Dispose() { }

}

