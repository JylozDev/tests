namespace Game.Rendering.WaterEffects;

public class WaterEffectsFeature : ScriptableRendererFeature
{
	private const float _maxReceiverDistance = 50; //Field offset: 0x0
	[CompilerGenerated]
	private static WaterEffectsFeature <Instance>k__BackingField; //Field offset: 0x0
	public WaterEffectsSettings Settings; //Field offset: 0x20
	private WaterEffectsSimulationPass _waterEffectsSimulationPass; //Field offset: 0x28
	private readonly HashSet<WaterEffectsReceiver> _waterEffectsReceivers; //Field offset: 0x30
	private bool _isSupported; //Field offset: 0x38

	public bool HasReceivers
	{
		 get { } //Length: 64
	}

	public private static WaterEffectsFeature Instance
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public WaterEffectsFeature() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

	private static void DisableSimulation() { }

	protected virtual void Dispose(bool disposing) { }

	private WaterEffectsReceiver FindClosestReceiver(Vector3 cameraPositionWS) { }

	public bool get_HasReceivers() { }

	[CompilerGenerated]
	public static WaterEffectsFeature get_Instance() { }

	public void RegisterReceiver(WaterEffectsReceiver waterEffectsReceiver) { }

	private void ReleaseSimulationPass() { }

	[CompilerGenerated]
	private static void set_Instance(WaterEffectsFeature value) { }

	public void SetEffectsEnabledIfSupported(bool enabled) { }

	public void UnregisterReceiver(WaterEffectsReceiver waterEffectsReceiver) { }

}

