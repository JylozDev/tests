namespace Game.Battle.EntityModel.Car;

public class VehicleDoorViewUpdater : IUpdater
{
	private readonly int _index; //Field offset: 0x10
	private readonly VehicleSeatSlotDescription _carSeatSlotDescription; //Field offset: 0x18
	private readonly VehicleSeatsModel _carSeatsModel; //Field offset: 0x20
	private readonly IPrimitiveModel<Boolean> _isWarpedModel; //Field offset: 0x28
	private readonly VehicleEntityView _vehicleEntityEntityEditor; //Field offset: 0x30
	private readonly Event _soundEvent; //Field offset: 0x38
	private bool _isOccupied; //Field offset: 0x40

	public VehicleDoorViewUpdater(int index, CharacterInVehiclesModel characterInVehiclesModel, VehicleSeatSlotDescription carSeatSlotDescription, VehicleSeatsModel carSeatsModel, IPrimitiveModel<Boolean> isWarpedModel, VehicleEntityView vehicleEntityEntityEditor, Event soundEvent) { }

	public override void Update() { }

}

