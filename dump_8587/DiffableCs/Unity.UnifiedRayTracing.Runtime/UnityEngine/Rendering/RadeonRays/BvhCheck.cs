namespace UnityEngine.Rendering.RadeonRays;

internal class BvhCheck
{
	private struct Triangle
	{
		public float3 v0; //Field offset: 0x0
		public float3 v1; //Field offset: 0xC
		public float3 v2; //Field offset: 0x18

	}

	internal class VertexBuffers
	{
		public GraphicsBuffer vertices; //Field offset: 0x10
		public GraphicsBuffer indices; //Field offset: 0x18
		public uint vertexBufferOffset; //Field offset: 0x20
		public uint vertexCount; //Field offset: 0x24
		public uint vertexStride; //Field offset: 0x28
		public uint indexBufferOffset; //Field offset: 0x2C
		public IndexFormat indexFormat; //Field offset: 0x30
		public uint indexCount; //Field offset: 0x34

		public VertexBuffers() { }

	}

	private sealed class VertexBuffersCPU
	{
		public Single[] vertices; //Field offset: 0x10
		public UInt32[] indices; //Field offset: 0x18
		public uint vertexStride; //Field offset: 0x20

		public VertexBuffersCPU() { }

	}

	private const uint kInvalidID = 4294967295; //Field offset: 0x0

	public BvhCheck() { }

	private static double CheckConsistency(VertexBuffers bvhVertexBuffers, GraphicsBuffer bvhBuffer, uint bvhBufferOffset, GraphicsBuffer bvhLeavesBuffer, uint bvhLeavesBufferOffset, BvhHeader header, uint primitiveCount) { }

	private static double CheckConsistency(VertexBuffers bvhVertexBuffers, GraphicsBuffer bvhBuffer, uint bvhBufferOffset, GraphicsBuffer bvhLeavesBuffer, uint bvhLeavesBufferOffset, uint primitiveCount) { }

	public static double CheckConsistency(VertexBuffers bvhVertexBuffers, BottomLevelLevelAccelStruct bvh, uint primitiveCount) { }

	public static double CheckConsistency(GraphicsBuffer bvhBuffer, uint bvhBufferOffset, uint primitiveCount) { }

	public static VertexBuffers Convert(MeshBuildInfo info) { }

	private static VertexBuffersCPU DownloadVertexData(VertexBuffers vertexBuffers) { }

	public static int ExtractBits(uint value, int startBit, int count) { }

	private static AABB GetAabb(VertexBuffersCPU bvhVertexBuffers, BvhNode[] bvhNodes, uint4[] bvhLeafNodes, uint nodeAddr, bool isTopLevel) { }

	private static uint3 GetFaceIndices(UInt32[] indices, uint triangleIdx) { }

	public static uint GetLeafNodeFirstPrim(uint nodeAddr) { }

	public static uint GetLeafNodePrimCount(uint nodeAddr) { }

	private static Triangle GetTriangle(Single[] vertices, uint stride, uint3 idx) { }

	private static float3 GetVertex(Single[] vertices, uint stride, uint idx) { }

	public static bool IsLeafNode(uint nodeAddr) { }

	public static double NodeSahCost(uint nodeAddr, AABB nodeAabb, AABB parentAabb) { }

	public static double SurfaceArea(AABB aabb) { }

}

