namespace UnityEngine.Rendering.Universal;

internal class TransparentSettingsPass : ScriptableRenderPass
{
	private bool m_shouldReceiveShadows; //Field offset: 0x60

	public TransparentSettingsPass(RenderPassEvent evt, bool shadowReceiveSupported) { }

	public static void ExecutePass(RasterCommandBuffer rasterCommandBuffer) { }

	public bool Setup() { }

}

