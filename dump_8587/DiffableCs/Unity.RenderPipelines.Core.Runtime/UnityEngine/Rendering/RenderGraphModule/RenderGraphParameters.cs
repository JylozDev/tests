namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
public struct RenderGraphParameters
{
	[Obsolete("Not used anymore. The debugging tools use the name of the object identified by executionId. #from(6000.3)")]
	public string executionName; //Field offset: 0x0
	public EntityId executionId; //Field offset: 0x8
	public bool generateDebugData; //Field offset: 0xC
	public int currentFrameIndex; //Field offset: 0x10
	public bool rendererListCulling; //Field offset: 0x14
	public ScriptableRenderContext scriptableRenderContext; //Field offset: 0x18
	public CommandBuffer commandBuffer; //Field offset: 0x20
	internal bool invalidContextForTesting; //Field offset: 0x28
	public RenderTextureUVOriginStrategy renderTextureUVOriginStrategy; //Field offset: 0x2C

}

