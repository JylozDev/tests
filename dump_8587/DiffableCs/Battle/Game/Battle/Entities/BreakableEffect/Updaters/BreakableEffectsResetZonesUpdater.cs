namespace Game.Battle.Entities.BreakableEffect.Updaters;

public class BreakableEffectsResetZonesUpdater : IUpdater
{
	private readonly BreakableEffectsViewModel _breakableEffectsViewModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly TimeModel _timeModel; //Field offset: 0x20

	public BreakableEffectsResetZonesUpdater(BattleModel battleModel, BreakableEffectsViewModel breakableEffectsViewModel) { }

	private bool CheckZoneEmpty(BreakableEffectZoneData zoneData, Vector3 playerPosition) { }

	public override void Update() { }

}

