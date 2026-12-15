namespace Game.Battle.LocationEffects;

public class LocationParticleEffectsModelUpdater : IUpdater
{
	private readonly SettlementModel _settlementModel; //Field offset: 0x10
	private readonly ParticleEffectsModel _particleEffectsModel; //Field offset: 0x18
	private readonly LocationPlotSpotsModel _locationPlotSpotsModel; //Field offset: 0x20
	private readonly LocationDescription _locationDescription; //Field offset: 0x28
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x30
	private readonly Dictionary<Int32, List`1<ValueTuple`2<ParticleEffectDescription, Matrix4x4>>> _particlesBySpot; //Field offset: 0x38
	private readonly Dictionary<Int32, List`1<Int32>> _activePlotsParticles; //Field offset: 0x40
	private bool _inited; //Field offset: 0x48

	public LocationParticleEffectsModelUpdater(SettlementModel settlementModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel) { }

	private void AddLocationParticlesToSpot(int spotIndex, List<ValueTuple`2<ParticleEffectDescription, Matrix4x4>> particleEffectViews) { }

	private void AddParticleToModel(ParticleEffectView particleEffectView) { }

	private void InitBySpotsPresetIndex() { }

	private void RemoveLocationParticlesFromSpot(int spotIndex) { }

	public override void Update() { }

}

