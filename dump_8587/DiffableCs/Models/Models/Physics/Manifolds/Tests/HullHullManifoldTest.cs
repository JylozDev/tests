namespace Models.Physics.Manifolds.Tests;

public static class HullHullManifoldTest
{
	[BurstCompile]
	private struct HullHullManifoldTestJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float3> Position1; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<quaternion> Orientation1; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<Int32> Hull1VertexStartIndex; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<Int32> Hull1VertexCount; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<Int32> Hull1EdgeStartIndex; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<Int32> Hull1EdgeCount; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<Int32> Hull1FaceStartIndex; //Field offset: 0x60
		[ReadOnly]
		public NativeArray<Int32> Hull1FaceCount; //Field offset: 0x70
		[ReadOnly]
		public NativeArray<float3> Hull1Vertices; //Field offset: 0x80
		[ReadOnly]
		public NativeArray<HullHalfEdgeData> Hull1Edges; //Field offset: 0x90
		[ReadOnly]
		public NativeArray<HullFaceData> Hull1Faces; //Field offset: 0xA0
		[ReadOnly]
		public NativeArray<PlaneData> Hull1Planes; //Field offset: 0xB0
		[ReadOnly]
		public NativeArray<Byte> SurfaceType1; //Field offset: 0xC0
		[ReadOnly]
		public NativeArray<float3> Position2; //Field offset: 0xD0
		[ReadOnly]
		public NativeArray<quaternion> Orientation2; //Field offset: 0xE0
		[ReadOnly]
		public NativeArray<Int32> Hull2VertexStartIndex; //Field offset: 0xF0
		[ReadOnly]
		public NativeArray<Int32> Hull2VertexCount; //Field offset: 0x100
		[ReadOnly]
		public NativeArray<Int32> Hull2EdgeStartIndex; //Field offset: 0x110
		[ReadOnly]
		public NativeArray<Int32> Hull2EdgeCount; //Field offset: 0x120
		[ReadOnly]
		public NativeArray<Int32> Hull2FaceStartIndex; //Field offset: 0x130
		[ReadOnly]
		public NativeArray<Int32> Hull2FaceCount; //Field offset: 0x140
		[ReadOnly]
		public NativeArray<float3> Hull2Vertices; //Field offset: 0x150
		[ReadOnly]
		public NativeArray<HullHalfEdgeData> Hull2Edges; //Field offset: 0x160
		[ReadOnly]
		public NativeArray<HullFaceData> Hull2Faces; //Field offset: 0x170
		[ReadOnly]
		public NativeArray<PlaneData> Hull2Planes; //Field offset: 0x180
		[ReadOnly]
		public NativeArray<Byte> SurfaceType2; //Field offset: 0x190
		[ReadOnly]
		public int MaxContactsCount; //Field offset: 0x1A0
		[ReadOnly]
		public NativeArray<NarrowPhaseContactCacheNative> CachePrev; //Field offset: 0x1A8
		[ReadOnly]
		public int EdgesCacheBatchSize; //Field offset: 0x1B8
		public NativeArray<SATEdgeCacheData> EdgesCache; //Field offset: 0x1C0
		[ReadOnly]
		public int ClippingPolygonCacheBatchSize; //Field offset: 0x1D0
		public NativeArray<float3> ClippingPolygonCache; //Field offset: 0x1D8
		[WriteOnly]
		public NativeArray<Int32> ManifoldPointsCount; //Field offset: 0x1E8
		[WriteOnly]
		public NativeArray<ManifoldPointNative> Manifolds; //Field offset: 0x1F8
		[WriteOnly]
		public NativeArray<NarrowPhaseContactCacheNative> Cache; //Field offset: 0x208

		public override void Execute(int index) { }

	}

	public const int MaxContactsCount = 4; //Field offset: 0x0
	public static readonly ManifoldBatchTestDelegate<HullHullManifoldTestInput> BatchTestDelegate; //Field offset: 0x0
	private static HullHullManifoldTestJob _job; //Field offset: 0x8

	private static HullHullManifoldTest() { }

	public static void Test(in Span<HullHullManifoldTestInput>& inputs, in ManifoldSettings settings, in Span<NarrowPhaseContactCache>& contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in Span<ManifoldTestOutputPointer>& outputPointers, in ManifoldPoint[] outputMemory) { }

}

