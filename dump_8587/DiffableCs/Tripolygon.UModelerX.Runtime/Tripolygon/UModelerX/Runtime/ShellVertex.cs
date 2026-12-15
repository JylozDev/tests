namespace Tripolygon.UModelerX.Runtime;

internal struct ShellVertex
{
	internal int vertexID; //Field offset: 0x0
	internal Vector3 normal; //Field offset: 0x4
	internal float scaleFactor; //Field offset: 0x10
	internal int outerVertexID; //Field offset: 0x14
	internal int innerVertexID; //Field offset: 0x18
	internal Int32[] borderVertexID; //Field offset: 0x20

}

