namespace Game.Battle.EntityModel.Car;

public class VehicleDoorsViewUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public VehicleDoorsViewUpdater(CharacterInVehiclesModel characterInVehiclesModel, VehicleSeatsModel seatsModel, IPrimitiveModel<Boolean> isWarpedModel, VehicleEntityView editor, Event doorSound) { }

	public override void Update() { }

}

