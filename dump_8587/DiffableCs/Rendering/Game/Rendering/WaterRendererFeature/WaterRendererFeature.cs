namespace Game.Rendering.WaterRendererFeature;

public class WaterRendererFeature : ScriptableRendererFeature
{
	internal class Settings
	{
		[CompilerGenerated]
		[SerializeField]
		private LayerMask <LayerMask>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private RenderPassEvent <TextureWriteRenderPassEvent>k__BackingField; //Field offset: 0x14

		public private LayerMask LayerMask
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private RenderPassEvent TextureWriteRenderPassEvent
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public Settings() { }

		[CompilerGenerated]
		public LayerMask get_LayerMask() { }

		[CompilerGenerated]
		public RenderPassEvent get_TextureWriteRenderPassEvent() { }

		[CompilerGenerated]
		private void set_LayerMask(LayerMask value) { }

		[CompilerGenerated]
		private void set_TextureWriteRenderPassEvent(RenderPassEvent value) { }

	}

	public const string WaterDepthOnlyTextureName = "_WaterDepthOnlyTexture"; //Field offset: 0x0
	public static readonly int WaterDepthOnlyTextureID; //Field offset: 0x0
	[SerializeField]
	private Settings _settings; //Field offset: 0x20
	private WaterDepthOnlyPass _waterDepthOnlyPass; //Field offset: 0x28
	private WaterShadingPass _waterShadingPass; //Field offset: 0x30

	private static WaterRendererFeature() { }

	public WaterRendererFeature() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

}

