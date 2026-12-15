namespace Game.Battle.Entities.BreakableEffect.Updaters;

public class BreakableEffectShotUpdater : IUpdater
{
	private readonly BreakableEffectsViewModel _breakableEffectsViewModel; //Field offset: 0x10
	private readonly CharactersShotsModel _charactersShotsModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly TimeModel _timeModel; //Field offset: 0x28
	private long _charactersTickIndex; //Field offset: 0x30
	private long _targetTickIndex; //Field offset: 0x38
	private readonly List<ValueTuple`2<Int32, RaycastHit>> _raycastResultsTmp; //Field offset: 0x40

	public BreakableEffectShotUpdater(BattleModel battleModel, BreakableEffectsViewModel breakableEffectsViewModel) { }

	private void RaycastShot(Vector3 startPos, Vector3 endPos) { }

	public override void Update() { }

	private void UpdateCharactersShots() { }

	private void UpdatePlayerShots() { }

}

