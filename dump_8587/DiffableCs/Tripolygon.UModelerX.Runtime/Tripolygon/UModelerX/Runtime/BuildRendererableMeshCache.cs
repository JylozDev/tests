namespace Tripolygon.UModelerX.Runtime;

public class BuildRendererableMeshCache
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public EdMeshCache meshCache; //Field offset: 0x10
		public EdMesh edMesh; //Field offset: 0x18

		public <>c__DisplayClass14_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_1
	{
		public EdLoopPool loopPool; //Field offset: 0x10
		public BoneWeight[] loopBoneWeights; //Field offset: 0x18
		public BoneWeight defaultBoneWeight; //Field offset: 0x20
		public <>c__DisplayClass14_0 CS$<>8__locals1; //Field offset: 0x40

		public <>c__DisplayClass14_1() { }

		internal void <WriteRenderableMeshCache>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_2
	{
		public int materialCount; //Field offset: 0x10
		public EdFacePool facePool; //Field offset: 0x18
		public Int32[] meshTriangleLength; //Field offset: 0x20
		public object faceCollectLock; //Field offset: 0x28
		public <>c__DisplayClass14_0 CS$<>8__locals2; //Field offset: 0x30

		public <>c__DisplayClass14_2() { }

		internal void <WriteRenderableMeshCache>b__1(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	private static VertexAttribute[] GetTexCoordAttributes; //Field offset: 0x0
	private EdBuildVersion cacheOptimizedBuildVersion; //Field offset: 0x10
	private int cacheCapactySize; //Field offset: 0x38
	private int cacheUsedSize; //Field offset: 0x3C
	private Int32[][] cacheMeshTriangles; //Field offset: 0x40
	private AABB Bounds; //Field offset: 0x48

	public EdBuildVersion CacheOptimizedBuildVersion
	{
		 get { } //Length: 29
	}

	public int ElementCapacity
	{
		 get { } //Length: 4
	}

	public int ElementSize
	{
		 get { } //Length: 4
	}

	private static BuildRendererableMeshCache() { }

	public BuildRendererableMeshCache() { }

	public void BuildRenderableMesh(EdMesh edMesh, RenderableMesh renderableMesh) { }

	public void ClearCache() { }

	public EdBuildVersion get_CacheOptimizedBuildVersion() { }

	public int get_ElementCapacity() { }

	public int get_ElementSize() { }

	private static int GetAutoGenerateSmoothNormalUVChannel(int bitFlag) { }

	private void WriteRenderableMeshCache(EdMesh edMesh, RenderableMesh renderableMesh, EdBuildHint hint) { }

}

