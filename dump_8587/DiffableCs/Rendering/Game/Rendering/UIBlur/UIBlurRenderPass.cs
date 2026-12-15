namespace Game.Rendering.UIBlur;

public class UIBlurRenderPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, UnsafeGraphContext> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__9_0(PassData data, UnsafeGraphContext context) { }

	}

	private class PassData
	{
		public Material Material; //Field offset: 0x10
		public int Passes; //Field offset: 0x18
		public TextureHandle ActiveColorTexture; //Field offset: 0x1C
		public TextureHandle[] BlurredTextures; //Field offset: 0x30

		public PassData() { }

	}

	private const string _uiBlurTextureName = "UIBlurRenderPassTexture"; //Field offset: 0x0
	private static readonly int _blurredTextureId; //Field offset: 0x0
	private static readonly int _blurOffset; //Field offset: 0x4
	private readonly Settings _settings; //Field offset: 0x60
	private readonly Material _material; //Field offset: 0x68
	private TextureHandle[] _blurredTexturesArray; //Field offset: 0x70
	private String[] _uiBlurTextureNames; //Field offset: 0x78

	private static UIBlurRenderPass() { }

	public UIBlurRenderPass(Settings settings, Material material) { }

	private void EnsureTextureArray() { }

	private static void ExecutePass(PassData data, UnsafeGraphContext context) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

