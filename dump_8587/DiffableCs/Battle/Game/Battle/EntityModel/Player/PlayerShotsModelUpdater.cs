namespace Game.Battle.EntityModel.Player;

public class PlayerShotsModelUpdater : IUpdater
{
	private readonly ClientImmunePopupModel _immuneModel; //Field offset: 0x10
	private readonly PlayerClientModel _clientModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly LocationHitsModel _locationHitsModel; //Field offset: 0x28
	private readonly TimeModel _timeModel; //Field offset: 0x30
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly FireModel _fireModel; //Field offset: 0x40
	private readonly WorldWaterZonesClientModel _waterZonesModel; //Field offset: 0x48
	private bool _wasFiring; //Field offset: 0x50

	public PlayerShotsModelUpdater(PlayerClientModel clientModel, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, TimeModel timeModel, PhysicsSceneModel physicsSceneModel, FireModel fireModel) { }

	private bool IsPointUnderWater(in Vector3 point) { }

	public override void Update() { }

}

