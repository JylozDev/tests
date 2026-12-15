namespace Game.Battle.Entities.Car;

public class VehicleTrunkAnimationUpdater : IUpdater
{
	private readonly VehicleEntityView _vehicleEntityEntityEditor; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly int _vehicleId; //Field offset: 0x20

	public VehicleTrunkAnimationUpdater(VehicleEntityView vehicleEntityEntityEditor, IBattleEntitiesModel battleEntitiesModel, int vehicleId) { }

	private bool IsTrunkOpened(int id) { }

	public override void Update() { }

}

