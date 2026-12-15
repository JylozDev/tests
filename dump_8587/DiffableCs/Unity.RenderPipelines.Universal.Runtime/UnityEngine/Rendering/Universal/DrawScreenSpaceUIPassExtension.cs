namespace UnityEngine.Rendering.Universal;

public static class DrawScreenSpaceUIPassExtension
{
	private static readonly int _sceneTextureId; //Field offset: 0x0
	private static int _frameSceneTextureIsSet; //Field offset: 0x4
	private static bool _sceneTextureIsSet; //Field offset: 0x8

	private static DrawScreenSpaceUIPassExtension() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetForceAmbientProbe() { }

	public static void SetSceneTexture() { }

	public static void UseSceneTextureIfSet(IBaseRenderGraphBuilder builder) { }

}

