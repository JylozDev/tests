namespace Game.Battle.ParticleEffect;

public class ParticleEffectsViewUpdater : IUpdater
{
	private readonly RegularGrid _regularGrid; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly ParticleEffectViewDescriptions _particleEffectViewDescriptions; //Field offset: 0x20
	private readonly Dictionary<Int32, IDisposableContent`1<ParticleEffectAnimationView>> _activeParticleSystems; //Field offset: 0x28
	private readonly List<ValueTuple`2<Int64, IDisposableContent`1<ParticleEffectAnimationView>>> _hideParticleSystems; //Field offset: 0x30
	private readonly ParticleEffectsModel _particleEffectsModel; //Field offset: 0x38
	private readonly IUpdater _gridUpdater; //Field offset: 0x40

	public ParticleEffectsViewUpdater(BattleModel battleModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	private void AddNewParticles() { }

	private void Dispose() { }

	private void RemoveExistingParticles() { }

	private void StartElement(int id) { }

	private void StopElement(int id) { }

	public override void Update() { }

	private void UpdateActiveParticleSystems() { }

	private void UpdateHideParticleSystems() { }

}

