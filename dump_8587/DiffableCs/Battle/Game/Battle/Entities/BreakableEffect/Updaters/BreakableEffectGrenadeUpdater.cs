namespace Game.Battle.Entities.BreakableEffect.Updaters;

public class BreakableEffectGrenadeUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x18
	private readonly TimeModel _timeModel; //Field offset: 0x20
	private readonly BreakableEffectsViewModel _breakableEffectsViewModel; //Field offset: 0x28
	private readonly List<ValueTuple`2<Int32, Vector3>> _overlapResultsTmp; //Field offset: 0x30

	public BreakableEffectGrenadeUpdater(BattleModel battleModel, BreakableEffectsViewModel breakableEffectsViewModel) { }

	private void GrenadeExplosion(Vector3 position, float radius) { }

	public override void Update() { }

}

