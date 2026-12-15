namespace Tripolygon.UModelerX.Runtime;

public struct EdElemPoolIDMapper
{
	public readonly Dictionary<Int32, Int32> VertexIDMapper; //Field offset: 0x0
	public readonly Dictionary<Int32, Int32> EdgeIDMapper; //Field offset: 0x8
	public readonly Dictionary<Int32, Int32> LoopIDMapper; //Field offset: 0x10
	public readonly Dictionary<Int32, Int32> FaceIDMapper; //Field offset: 0x18
	public readonly Dictionary<Int32, Int32> FaceHoleIDMapper; //Field offset: 0x20
	public readonly Dictionary<Int32, Int32> UVIDMapper; //Field offset: 0x28

	public EdElemPoolIDMapper(Dictionary<Int32, Int32> inVertexIDMapper, Dictionary<Int32, Int32> inEdgeIDMapper, Dictionary<Int32, Int32> inLoopIDMapper, Dictionary<Int32, Int32> inFaceIDMapper, Dictionary<Int32, Int32> inFaceHoleIDMapper, Dictionary<Int32, Int32> inUVIDMapper) { }

}

