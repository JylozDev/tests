namespace Game.Battle.UiUpdater;

public class VehicleMapPositionUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly TimeModel _time; //Field offset: 0x18
	private readonly VehicleOwnersModel _vehicleOwnersModel; //Field offset: 0x20
	private readonly MovementTimeline _movementTimeline; //Field offset: 0x28
	private long _tickIndex; //Field offset: 0x30

	public VehicleMapPositionUpdater(IBattleEntitiesModel battleEntitiesModel, TimeModel time, VehicleOwnersModel vehicleOwnersModel) { }

	private bool TryGetSpawnedVehicleTransform(PlayerEntityModel player, out IPositionModel position, out IRotationModel rotation) { }

	public override void Update() { }

}

