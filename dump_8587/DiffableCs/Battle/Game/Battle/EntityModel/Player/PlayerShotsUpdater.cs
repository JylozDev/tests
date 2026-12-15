namespace Game.Battle.EntityModel.Player;

public class PlayerShotsUpdater : IUpdater
{
	private readonly PlayerClientModel _clientModel; //Field offset: 0x10
	private readonly ShotResultModel _shotResultModel; //Field offset: 0x18
	private readonly ShotArgsModel _shotArgsModel; //Field offset: 0x20
	private readonly FireModel _fireModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly TimeModel _timeModel; //Field offset: 0x38
	private readonly int _id; //Field offset: 0x40
	private long _lastShotTickIndex; //Field offset: 0x48
	private long _lastShotTs; //Field offset: 0x50

	public PlayerShotsUpdater(PlayerEntityModel playerEntityModel, ShotResultModel shotResultModel, ShotArgsModel shotArgsModel, FireModel fireModel, IBattleEntitiesModel battleEntitiesModel, TimeModel timeModel) { }

	public override void Update() { }

}

