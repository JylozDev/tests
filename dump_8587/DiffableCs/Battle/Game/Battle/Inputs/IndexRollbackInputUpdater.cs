namespace Game.Battle.Inputs;

public class IndexRollbackInputUpdater : IUpdater
{
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly TimeModel _time; //Field offset: 0x20
	private readonly BattleModeDescription _battleMode; //Field offset: 0x28
	private long _lastTickIndex; //Field offset: 0x30

	public IndexRollbackInputUpdater(BattleInputModel battleInputModel, IBattleEntitiesModel battleEntitiesModel, TimeModel time, BattleModeDescription battleMode) { }

	public override void Update() { }

}

