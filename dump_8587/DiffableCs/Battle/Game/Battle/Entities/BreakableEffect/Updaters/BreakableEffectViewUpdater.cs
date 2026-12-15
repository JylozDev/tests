namespace Game.Battle.Entities.BreakableEffect.Updaters;

public class BreakableEffectViewUpdater : IUpdater
{
	private class BreakableEffectInstance
	{
		public BreakableEffectData BreakableEffectData; //Field offset: 0x10
		public IDisposableContent<CompositeBreakableAnimationView> AnimationDisposable; //Field offset: 0x18
		public IDisposableContent<CompositeBreakableAnimationView> PostAnimationDisposable; //Field offset: 0x20
		public long StartTime; //Field offset: 0x28

		public BreakableEffectInstance() { }

	}

	private readonly BreakableEffectsViewModel _breakableEffectsViewModel; //Field offset: 0x10
	private readonly BreakableColliderHitTypeViewDescriptions _breakableColliderHitTypeViewDescriptions; //Field offset: 0x18
	private readonly ParticleSpawner _particleSpawner; //Field offset: 0x20
	private readonly SoundEmitter _soundEmitter; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly Dictionary<BreakableEffectData, BreakableEffectInstance> _instances; //Field offset: 0x38

	public BreakableEffectViewUpdater(BreakableEffectsViewModel breakableEffectsViewModel, BreakableColliderHitTypeViewDescriptions breakableColliderHitTypeViewDescriptions, ParticleSpawner particleSpawner, SoundEmitter soundEmitter, INow now, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__6_0() { }

	private void Dispose(BreakableEffectInstance instance) { }

	private void DisposeAnimation(BreakableEffectInstance instance) { }

	private void DisposePostAnimation(BreakableEffectInstance instance) { }

	private void StartBreakEffect(BreakableEffectData breakableEffectData) { }

	public override void Update() { }

}

