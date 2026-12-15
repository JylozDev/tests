namespace Game.Battle.Entities.Player.Updaters;

public class PlayerTeleportUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private long _lastTeleportTs; //Field offset: 0x18

	public PlayerTeleportUpdater(IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

