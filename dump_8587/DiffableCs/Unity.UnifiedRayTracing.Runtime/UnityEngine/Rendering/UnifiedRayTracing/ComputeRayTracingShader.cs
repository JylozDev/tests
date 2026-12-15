namespace UnityEngine.Rendering.UnifiedRayTracing;

internal class ComputeRayTracingShader : IRayTracingShader
{
	private readonly ComputeShader m_Shader; //Field offset: 0x10
	private readonly int m_KernelIndex; //Field offset: 0x18
	private readonly int m_ComputeIndirectDispatchDimsKernelIndex; //Field offset: 0x1C
	private uint3 m_ThreadGroupSizes; //Field offset: 0x20
	private readonly GraphicsBuffer m_DispatchBuffer; //Field offset: 0x30

	internal ComputeRayTracingShader(ComputeShader shader, string dispatchFuncName, GraphicsBuffer dispatchBuffer) { }

	public override void Dispatch(CommandBuffer cmd, GraphicsBuffer scratchBuffer, GraphicsBuffer argsBuffer) { }

	public override void Dispatch(CommandBuffer cmd, GraphicsBuffer scratchBuffer, uint width, uint height, uint depth) { }

	internal void DispatchIndirect(CommandBuffer cmd, GraphicsBuffer scratchBuffer, GraphicsBuffer argsBuffer) { }

	public override uint3 GetThreadGroupSizes() { }

	public override ulong GetTraceScratchBufferRequiredSizeInBytes(uint width, uint height, uint depth) { }

	public override void SetAccelerationStructure(CommandBuffer cmd, string name, IRayTracingAccelStruct accelStruct) { }

	public override void SetBufferParam(CommandBuffer cmd, int nameID, ComputeBuffer buffer) { }

	public override void SetBufferParam(CommandBuffer cmd, int nameID, GraphicsBuffer buffer) { }

	public override void SetConstantBufferParam(CommandBuffer cmd, int nameID, GraphicsBuffer buffer, int offset, int size) { }

	public override void SetConstantBufferParam(CommandBuffer cmd, int nameID, ComputeBuffer buffer, int offset, int size) { }

	public override void SetFloatParam(CommandBuffer cmd, int nameID, float val) { }

	internal void SetIndirectDispatchDimensions(CommandBuffer cmd, GraphicsBuffer argsBuffer) { }

	public override void SetIntParam(CommandBuffer cmd, int nameID, int val) { }

	public override void SetMatrixParam(CommandBuffer cmd, int nameID, Matrix4x4 val) { }

	public override void SetTextureParam(CommandBuffer cmd, int nameID, RenderTargetIdentifier rt) { }

	public override void SetVectorParam(CommandBuffer cmd, int nameID, Vector4 val) { }

}

