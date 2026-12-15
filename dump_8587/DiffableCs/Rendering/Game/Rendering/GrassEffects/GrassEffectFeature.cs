namespace Game.Rendering.GrassEffects;

public class GrassEffectFeature : ScriptableRendererFeature
{
	internal class Settings
	{
		public RenderPassEvent PassEvent; //Field offset: 0x10
		public ComputeShader GrassEffectGridShader; //Field offset: 0x18
		[Range(0, 1)]
		public float EmitterBendStrength; //Field offset: 0x20

		public Settings() { }

	}

	[CompilerGenerated]
	private static GrassEffectFeature <Instance>k__BackingField; //Field offset: 0x0
	[SerializeField]
	private Settings _settings; //Field offset: 0x20
	private GrassEffectGridPass _gridPass; //Field offset: 0x28
	private bool _isSupported; //Field offset: 0x30

	public private static GrassEffectFeature Instance
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public GrassEffectFeature() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

	protected virtual void Dispose(bool disposing) { }

	[CompilerGenerated]
	public static GrassEffectFeature get_Instance() { }

	private void ReleaseGridPass() { }

	[CompilerGenerated]
	private static void set_Instance(GrassEffectFeature value) { }

	public void SetEffectsEnabledIfSupported(bool enabled) { }

}

