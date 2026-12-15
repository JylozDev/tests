namespace UnityEngine.Rendering.UnifiedRayTracing;

public sealed class RayTracingContext : IDisposable
{
	[CompilerGenerated]
	private RayTracingResources <Resources>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private RayTracingBackend <BackendType>k__BackingField; //Field offset: 0x18
	private readonly IRayTracingBackend m_Backend; //Field offset: 0x20
	private readonly ReferenceCounter m_AccelStructCounter; //Field offset: 0x28
	private readonly GraphicsBuffer m_DispatchBuffer; //Field offset: 0x30

	public private RayTracingBackend BackendType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private RayTracingResources Resources
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RayTracingContext(RayTracingBackend backend, RayTracingResources resources) { }

	public RayTracingContext(RayTracingResources resources) { }

	public IRayTracingAccelStruct CreateAccelerationStructure(AccelerationStructureOptions options) { }

	public IRayTracingShader CreateRayTracingShader(object shader) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public RayTracingBackend get_BackendType() { }

	[CompilerGenerated]
	public RayTracingResources get_Resources() { }

	public ulong GetRequiredTraceScratchBufferSizeInBytes(uint width, uint height, uint depth) { }

	public static uint GetScratchBufferStrideInBytes() { }

	public static bool IsBackendSupported(RayTracingBackend backend) { }

	public IRayTracingShader LoadRayTracingShaderFromAssetBundle(AssetBundle assetBundle, string name) { }

	[CompilerGenerated]
	private void set_BackendType(RayTracingBackend value) { }

	[CompilerGenerated]
	private void set_Resources(RayTracingResources value) { }

}

