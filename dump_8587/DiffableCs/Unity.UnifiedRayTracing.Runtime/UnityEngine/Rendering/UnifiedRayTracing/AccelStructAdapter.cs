namespace UnityEngine.Rendering.UnifiedRayTracing;

internal sealed class AccelStructAdapter : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Converter<InstanceIDs, Int32> <>9__26_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <GetInstanceIDs>b__26_0(InstanceIDs item) { }

	}

	private struct InstanceIDs
	{
		public int InstanceID; //Field offset: 0x0
		public int AccelStructID; //Field offset: 0x4
		public Mesh OwnedMesh; //Field offset: 0x8

	}

	private IRayTracingAccelStruct _accelStruct; //Field offset: 0x10
	private AccelStructInstances _instances; //Field offset: 0x18
	private readonly Dictionary<Int32, InstanceIDs[]> _objectHandleToInstances; //Field offset: 0x20

	public GeometryPool GeometryPool
	{
		 get { } //Length: 27
	}

	internal AccelStructInstances Instances
	{
		internal get { } //Length: 5
	}

	public AccelStructAdapter(IRayTracingAccelStruct accelStruct, GeometryPool geometryPool) { }

	public AccelStructAdapter(IRayTracingAccelStruct accelStruct, RayTracingResources resources) { }

	private void AddHeightmap(TerrainDesc terrainDesc, ref List<InstanceIDs>& instanceHandles) { }

	public void AddInstance(int objectHandle, Component meshRendererOrTerrain, Span<UInt32> perSubMeshMask, Span<UInt32> perSubMeshMaterialIDs, Span<Boolean> perSubMeshIsOpaque, uint renderingLayerMask) { }

	public void AddInstance(int objectHandle, Mesh mesh, Matrix4x4 localToWorldMatrix, Span<UInt32> perSubMeshMask, Span<UInt32> perSubMeshMaterialIDs, Span<Boolean> perSubMeshIsOpaque, uint renderingLayerMask) { }

	private void AddInstance(int objectHandle, TerrainDesc terrainDesc) { }

	private InstanceIDs AddInstance(MeshInstanceDesc instanceDesc, uint materialID, uint renderingLayerMask) { }

	private void AddTrees(TerrainDesc terrainDesc, ref List<InstanceIDs>& instanceHandles) { }

	public void Bind(CommandBuffer cmd, string propertyName, IRayTracingShader shader) { }

	public void Build(CommandBuffer cmd, ref GraphicsBuffer scratchBuffer) { }

	public override void Dispose() { }

	public GeometryPool get_GeometryPool() { }

	internal AccelStructInstances get_Instances() { }

	public IRayTracingAccelStruct GetAccelerationStructure() { }

	public bool GetInstanceIDs(int rendererID, out Int32[] instanceIDs) { }

	public void NextFrame() { }

	public void RemoveInstance(int objectHandle) { }

	public void UpdateInstanceMask(int objectHandle, Span<UInt32> perSubMeshMask) { }

	public void UpdateInstanceMask(int objectHandle, uint mask) { }

	public void UpdateInstanceMaterialIDs(int objectHandle, Span<UInt32> perSubMeshMaterialIDs) { }

	public void UpdateInstanceTransform(int objectHandle, Matrix4x4 localToWorldMatrix) { }

}

