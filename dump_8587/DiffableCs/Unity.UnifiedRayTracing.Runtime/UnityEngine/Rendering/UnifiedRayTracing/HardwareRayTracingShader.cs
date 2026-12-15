namespace UnityEngine.Rendering.UnifiedRayTracing;

internal class HardwareRayTracingShader : IRayTracingShader
{
	private readonly RayTracingShader m_Shader; //Field offset: 0x10
	private readonly string m_ShaderDispatchFuncName; //Field offset: 0x18

	internal HardwareRayTracingShader(RayTracingShader shader, string dispatchFuncName, GraphicsBuffer unused) { }

	public override void Dispatch(CommandBuffer cmd, GraphicsBuffer scratchBuffer, uint width, uint height, uint depth) { }

	public override void Dispatch(CommandBuffer cmd, GraphicsBuffer scratchBuffer, GraphicsBuffer argsBuffer) { }

	public override uint3 GetThreadGroupSizes() { }

	public override ulong GetTraceScratchBufferRequiredSizeInBytes(uint width, uint height, uint depth) { }

	public override void SetAccelerationStructure(CommandBuffer cmd, string name, IRayTracingAccelStruct accelStruct) { }

	public override void SetBufferParam(CommandBuffer cmd, int nameID, GraphicsBuffer buffer) { }

	public override void SetBufferParam(CommandBuffer cmd, int nameID, ComputeBuffer buffer) { }

	public override void SetConstantBufferParam(CommandBuffer cmd, int nameID, GraphicsBuffer buffer, int offset, int size) { }

	public override void SetConstantBufferParam(CommandBuffer cmd, int nameID, ComputeBuffer buffer, int offset, int size) { }

	public override void SetFloatParam(CommandBuffer cmd, int nameID, float val) { }

	public override void SetIntParam(CommandBuffer cmd, int nameID, int val) { }

	public override void SetMatrixParam(CommandBuffer cmd, int nameID, Matrix4x4 val) { }

	public override void SetTextureParam(CommandBuffer cmd, int nameID, RenderTargetIdentifier rt) { }

	public override void SetVectorParam(CommandBuffer cmd, int nameID, Vector4 val) { }

}

