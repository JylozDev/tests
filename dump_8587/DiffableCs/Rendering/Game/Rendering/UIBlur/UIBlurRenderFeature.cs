namespace Game.Rendering.UIBlur;

[HelpURL("https://confluence.i.kefir.games/pages/viewpage.action?pageId=146019191")]
public class UIBlurRenderFeature : ScriptableRendererFeature
{
	internal class Settings
	{
		public RenderPassEvent Event; //Field offset: 0x10
		public Shader BlurShader; //Field offset: 0x18
		[Range(1, 10)]
		public int Passes; //Field offset: 0x20
		[Range(0.5, 5)]
		public float BlurOffset; //Field offset: 0x24

		public Settings() { }

	}

	public static int BlurReceiversCount; //Field offset: 0x0
	[SerializeField]
	private Settings _settings; //Field offset: 0x20
	private UIBlurRenderPass _pass; //Field offset: 0x28
	private Material _material; //Field offset: 0x30

	public UIBlurRenderFeature() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

	protected virtual void Dispose(bool disposing) { }

}

