namespace UnityEngine.Rendering.UnifiedRayTracing;

[BurstCompile]
internal struct ComputeTerrainMeshJob : IJobParallelFor
{
	[ReadOnly]
	public NativeArray<Single> heightmap; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<Boolean> holes; //Field offset: 0x10
	public int width; //Field offset: 0x20
	public int height; //Field offset: 0x24
	public float3 heightmapScale; //Field offset: 0x28
	public NativeArray<float3> positions; //Field offset: 0x38
	public NativeArray<float2> uvs; //Field offset: 0x48
	public NativeArray<float3> normals; //Field offset: 0x58
	[NativeDisableParallelForRestriction]
	public NativeArray<Int32> indices; //Field offset: 0x68

	private static float3 CalculateTerrainNormal(NativeArray<Single> heightmap, int x, int y, int width, int height, float3 scale) { }

	public void DisposeArrays() { }

	public override void Execute(int index) { }

	private static float SampleHeight(int x, int y, int width, int height, NativeArray<Single> heightmap, float scale) { }

}

