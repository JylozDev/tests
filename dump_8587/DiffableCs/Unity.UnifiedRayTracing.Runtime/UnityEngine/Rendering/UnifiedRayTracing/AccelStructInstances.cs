namespace UnityEngine.Rendering.UnifiedRayTracing;

internal sealed class AccelStructInstances : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<RTInstance, RTInstance> <>9__22_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal RTInstance <NextFrame>b__22_0(RTInstance instance) { }

	}

	internal class InstanceEntry
	{
		public GeometryPoolHandle geometryPoolHandle; //Field offset: 0x10
		public Allocation indexInInstanceBuffer; //Field offset: 0x14
		public uint instanceMask; //Field offset: 0x20
		public uint vertexOffset; //Field offset: 0x24
		public uint indexOffset; //Field offset: 0x28

		public InstanceEntry() { }

	}

	internal struct RTInstance
	{
		public float4x4 localToWorld; //Field offset: 0x0
		public float4x4 previousLocalToWorld; //Field offset: 0x40
		public float4x4 localToWorldNormals; //Field offset: 0x80
		public uint renderingLayerMask; //Field offset: 0xC0
		public uint instanceMask; //Field offset: 0xC4
		public uint userMaterialID; //Field offset: 0xC8
		public uint geometryIndex; //Field offset: 0xCC

	}

	private readonly GeometryPool m_GeometryPool; //Field offset: 0x10
	private readonly PersistentGpuArray<RTInstance> m_InstanceBuffer; //Field offset: 0x18
	private readonly Dictionary<Int32, InstanceEntry> m_Instances; //Field offset: 0x20
	private uint m_FrameTimestamp; //Field offset: 0x28
	private uint m_TransformTouchedLastTimestamp; //Field offset: 0x2C

	public GeometryPool geometryPool
	{
		 get { } //Length: 5
	}

	public GraphicsBuffer indexBuffer
	{
		 get { } //Length: 27
	}

	public PersistentGpuArray<RTInstance> instanceBuffer
	{
		 get { } //Length: 5
	}

	public bool instanceListValid
	{
		 get { } //Length: 9
	}

	public IReadOnlyCollection<InstanceEntry> instances
	{
		 get { } //Length: 68
	}

	public GraphicsBuffer vertexBuffer
	{
		 get { } //Length: 27
	}

	internal AccelStructInstances(GeometryPool geometryPool) { }

	public int AddInstance(MeshInstanceDesc meshInstance, uint materialID, uint renderingLayerMask) { }

	private void AddInstance(Allocation slotAllocation, in MeshInstanceDesc meshInstance, uint materialID, uint renderingLayerMask) { }

	public int AddInstances(Span<MeshInstanceDesc> meshInstances, Span<UInt32> materialIDs, Span<UInt32> renderingLayerMask) { }

	public void Bind(CommandBuffer cmd, IRayTracingShader shader) { }

	public void ClearInstances() { }

	public override void Dispose() { }

	public GeometryPool get_geometryPool() { }

	public GraphicsBuffer get_indexBuffer() { }

	public PersistentGpuArray<RTInstance> get_instanceBuffer() { }

	public bool get_instanceListValid() { }

	public IReadOnlyCollection<InstanceEntry> get_instances() { }

	public GraphicsBuffer get_vertexBuffer() { }

	public MeshChunk GetEntryGeomAllocation(GeometryPoolHandle handle, int submeshIndex) { }

	public int GetInstanceCount() { }

	public void NextFrame() { }

	private static float4x4 NormalMatrix(float4x4 m) { }

	public void RemoveInstance(int instanceHandle) { }

	public void UpdateInstanceMask(int instanceHandle, uint mask) { }

	public void UpdateInstanceMaterialID(int instanceHandle, uint materialID) { }

	public void UpdateInstanceTransform(int instanceHandle, Matrix4x4 localToWorldMatrix) { }

	public void UpdateRenderingLayerMask(int instanceHandle, uint renderingLayerMask) { }

}

