namespace Utils.Builder.Content.Water.Scripts.QuadTree.Jobs;

[BurstCompile]
public struct WaterQuadTreeCulling : IJobParallelFor
{
	[ReadOnly]
	public NativeArray<Int32> QuadTreeRootNodesIds; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<WaterQuadTreeNode> QuadTreeNodes; //Field offset: 0x10
	[ReadOnly]
	public float3 CameraPosition; //Field offset: 0x20
	[ReadOnly]
	public NativeArray<Single> NodeSwitchSquareDistances; //Field offset: 0x30
	[ReadOnly]
	public NativeArray<Vector3> NodeScales; //Field offset: 0x40
	[ReadOnly]
	public NativeArray<Plane> Planes; //Field offset: 0x50
	[ReadOnly]
	public int MaxDeepness; //Field offset: 0x60
	[WriteOnly]
	public ParallelWriter<WaterQuadTreeNodeRenderData> RenderData; //Field offset: 0x68

	private void AddNodesToRender(WaterQuadTreeNode node) { }

	public override void Execute(int index) { }

}

