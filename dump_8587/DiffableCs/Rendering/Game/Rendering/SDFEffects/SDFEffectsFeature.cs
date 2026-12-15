namespace Game.Rendering.SDFEffects;

public class SDFEffectsFeature : ScriptableRendererFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<SDFEffectView> <>9__18_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <EnsureGridPass>b__18_0(SDFEffectView view) { }

	}

	[CompilerGenerated]
	private static SDFEffectsFeature <Instance>k__BackingField; //Field offset: 0x0
	public RenderPassEvent PassEvent; //Field offset: 0x20
	public ComputeShader SDFEffectGridShader; //Field offset: 0x28
	private SDFEffectsGridPass _gridPass; //Field offset: 0x30
	private readonly HashSet<SDFEffectView> _emitters; //Field offset: 0x38
	[CompilerGenerated]
	private bool <IsSupported>k__BackingField; //Field offset: 0x40

	public private static SDFEffectsFeature Instance
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public private bool IsSupported
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public SDFEffectsFeature() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

	protected virtual void Dispose(bool disposing) { }

	public void DrawGizmos() { }

	private void EnsureGridPass() { }

	[CompilerGenerated]
	public static SDFEffectsFeature get_Instance() { }

	[CompilerGenerated]
	public bool get_IsSupported() { }

	public void RegisterEmitter(SDFEffectView view) { }

	private void ReleaseGridPass() { }

	[CompilerGenerated]
	private static void set_Instance(SDFEffectsFeature value) { }

	[CompilerGenerated]
	private void set_IsSupported(bool value) { }

	public void SetEffectsEnabledIfSupported(bool enabled) { }

	public void UnregisterEmitter(SDFEffectView view) { }

}

