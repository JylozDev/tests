namespace UnityEngine.Rendering.Universal;

[Obsolete("Moved to UniversalRenderPipelineRuntimeXRResources on GraphicsSettings. #from(2023.3)")]
public class XRSystemData : ScriptableObject
{
	[Obsolete("Moved to UniversalRenderPipelineRuntimeXRResources on GraphicsSettings. #from(2023.3)")]
	[ReloadGroup]
	internal sealed class ShaderResources
	{
		[Reload("Shaders/XR/XROcclusionMesh.shader", Package::Root (1))]
		public Shader xrOcclusionMeshPS; //Field offset: 0x10
		[Reload("Shaders/XR/XRMirrorView.shader", Package::Root (1))]
		public Shader xrMirrorViewPS; //Field offset: 0x18

		public ShaderResources() { }

	}

	[Obsolete("Moved to UniversalRenderPipelineRuntimeXRResources on GraphicsSettings. #from(2023.3)")]
	public ShaderResources shaders; //Field offset: 0x18

	public XRSystemData() { }

}

