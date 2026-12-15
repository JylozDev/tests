namespace UnityEngine.Rendering.UnifiedRayTracing;

internal sealed class HardwareRayTracingAccelStruct : IRayTracingAccelStruct, IDisposable
{
	[CompilerGenerated]
	private readonly RayTracingAccelerationStructure <accelStruct>k__BackingField; //Field offset: 0x10
	private readonly RayTracingAccelerationStructureBuildFlags m_BuildFlags; //Field offset: 0x18
	private readonly Dictionary<Int32, Mesh> m_Meshes; //Field offset: 0x20
	private readonly ReferenceCounter m_Counter; //Field offset: 0x28

	public RayTracingAccelerationStructure accelStruct
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal HardwareRayTracingAccelStruct(AccelerationStructureOptions options, ReferenceCounter counter) { }

	public override int AddInstance(MeshInstanceDesc meshInstance) { }

	public override void Build(CommandBuffer cmd, GraphicsBuffer scratchBuffer) { }

	[Conditional("UNITY_ASSERTIONS")]
	private void CheckInstanceHandleIsValid(int instanceHandle) { }

	public override void ClearInstances() { }

	public override void Dispose() { }

	[CompilerGenerated]
	public RayTracingAccelerationStructure get_accelStruct() { }

	public override ulong GetBuildScratchBufferRequiredSizeInBytes() { }

	public override void RemoveInstance(int instanceHandle) { }

	public override void UpdateInstanceID(int instanceHandle, uint instanceID) { }

	public override void UpdateInstanceMask(int instanceHandle, uint mask) { }

	public override void UpdateInstanceTransform(int instanceHandle, Matrix4x4 localToWorldMatrix) { }

}

