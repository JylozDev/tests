namespace Game.Battle.HitBoxes;

public class PlayerHitBoxDebugUpdater : IUpdater
{
	private readonly HitBoxesModel _playerDebugHitBoxesModel; //Field offset: 0x10
	private readonly HitBoxCharactersData _hitBoxCharactersData; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly TimeModel _time; //Field offset: 0x28
	private readonly BattleModeDescription _battleMode; //Field offset: 0x30
	private readonly int _hitBoxId; //Field offset: 0x38

	public PlayerHitBoxDebugUpdater(HitBoxesModel playerDebugHitBoxesModel, IBattleEntitiesModel battleEntitiesModel, TimeModel time, BattleModeDescription battleMode) { }

	public override void Update() { }

}

