namespace Utils.Builder.Content.Water.Scripts.QuadTree;

public class WaterQuadTreeRenderer : IDisposable
{
	private const string _waterShadingPassName = "WaterShading"; //Field offset: 0x0
	private const string _waterDepthOnlyPassName = "WaterDepthOnly"; //Field offset: 0x0
	private readonly WaterQuadTreeSettings _settings; //Field offset: 0x10
	private readonly WaterQuadTreeMeshes _meshes; //Field offset: 0x18
	private Material _waterMaterial; //Field offset: 0x20
	private Material _waterLodMaterial; //Field offset: 0x28
	private Material _depthMaterial; //Field offset: 0x30
	private Material _depthLodMaterial; //Field offset: 0x38
	private readonly Dictionary<Byte, List`1<WaterQuadTreeRenderBatch>> _batches; //Field offset: 0x40
	private readonly CameraPlanes _cameraPlanes; //Field offset: 0x48
	private NativeArray<Int32> _quadTreeRootNodesIds; //Field offset: 0x50
	private NativeArray<WaterQuadTreeNode> _quadTreeNodes; //Field offset: 0x60
	private NativeArray<Single> _nodeSwitchSquareDistances; //Field offset: 0x70
	private NativeArray<Vector3> _nodeScales; //Field offset: 0x80
	private NativeList<WaterQuadTreeNodeRenderData> _renderData; //Field offset: 0x90
	private JobHandle _jobHandle; //Field offset: 0x98
	private Camera _camera; //Field offset: 0xA8
	private bool _batchesPrepared; //Field offset: 0xB0

	public WaterQuadTreeRenderer(WaterQuadTreeData data, WaterQuadTreeSettings settings, WaterQuadTreeMeshes meshes, Material waterMaterial, Material waterLodMaterial) { }

	private void CreateMaterialInstances(Material waterMaterial, Material waterLodMaterial) { }

	private void DestroyMaterialInstances() { }

	public override void Dispose() { }

	public void Draw() { }

	public void Update(WaterQuadTreeQualitySettings quadTreeQualitySettings, int maxDeepness) { }

}

