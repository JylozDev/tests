namespace Game.Battle.Entities.Player.Updaters;

public class PlayerRegenerationBarUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly RegenerationBarView _view; //Field offset: 0x20
	private TimeEffectModel _healEffectModel; //Field offset: 0x28

	public PlayerRegenerationBarUpdater(IBattleEntitiesModel battleEntitiesModel, INow now, RegenerationBarView view) { }

	public override void Update() { }

}

