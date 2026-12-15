namespace UnityEngine.Rendering.UnifiedRayTracing;

internal class ComputeRayTracingBackend : IRayTracingBackend
{
	private readonly RayTracingResources m_Resources; //Field offset: 0x10

	public ComputeRayTracingBackend(RayTracingResources resources) { }

	public override IRayTracingAccelStruct CreateAccelerationStructure(AccelerationStructureOptions options, ReferenceCounter counter) { }

	public override IRayTracingShader CreateRayTracingShader(object shader, string kernelName, GraphicsBuffer dispatchBuffer) { }

	public override ulong GetRequiredTraceScratchBufferSizeInBytes(uint width, uint height, uint depth) { }

}

