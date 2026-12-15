namespace Game.Battle.Entities.Player.Vehicle.Models.CharacterInVehicleAnimationModel;

public class CharacterInCarAnimationModel : ICharacterInVehicleAnimationModel
{
	private const float _directionXCoef = 3; //Field offset: 0x0
	private const float _directionZCoef = 4; //Field offset: 0x0
	private readonly CharacterAnimationView _animationView; //Field offset: 0x10
	private readonly VehicleSeatTypeViewDescriptions _vehicleSeatTypeViewDescriptions; //Field offset: 0x18
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x20
	private readonly InVehicleModel _inVehicleModel; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private CarModel _car; //Field offset: 0x38
	private bool _isDriver; //Field offset: 0x40
	private float _lookDirectionX; //Field offset: 0x44
	private float _lookDirectionZ; //Field offset: 0x48

	public CharacterInCarAnimationModel(CharacterAnimationView animationView, VehicleSeatTypeViewDescriptions vehicleSeatTypeViewDescriptions, WorldEntitiesModel worldEntitiesModel, InVehicleModel inVehicleModel, INow now) { }

	private int GetSeatType(VehicleSeatsModel seats) { }

	public override void OnUpdate() { }

	public override void OnVehicleEnter(bool hasAnim) { }

	public override void OnVehicleLeave() { }

	private bool TryGetVehicle(out CarModel carModel) { }

}

