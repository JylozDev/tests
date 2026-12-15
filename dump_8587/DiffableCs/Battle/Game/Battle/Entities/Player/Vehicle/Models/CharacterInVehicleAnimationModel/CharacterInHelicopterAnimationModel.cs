namespace Game.Battle.Entities.Player.Vehicle.Models.CharacterInVehicleAnimationModel;

public class CharacterInHelicopterAnimationModel : ICharacterInVehicleAnimationModel
{
	private const float _changeSpeed = 3; //Field offset: 0x0
	private readonly CharacterAnimationView _animationView; //Field offset: 0x10
	private readonly VehicleSeatTypeViewDescriptions _seatTypeViewDescriptions; //Field offset: 0x18
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x20
	private readonly InVehicleModel _inVehicleModel; //Field offset: 0x28
	private HelicopterModel _helicopter; //Field offset: 0x30
	private bool _isDriver; //Field offset: 0x38
	private float _yaw; //Field offset: 0x3C
	private float _pitch; //Field offset: 0x40
	private float _roll; //Field offset: 0x44

	public CharacterInHelicopterAnimationModel(CharacterAnimationView animationView, VehicleSeatTypeViewDescriptions seatTypeViewDescriptions, WorldEntitiesModel worldEntitiesModel, InVehicleModel inVehicleModel) { }

	private int GetSeatType(VehicleSeatsModel seats) { }

	public override void OnUpdate() { }

	public override void OnVehicleEnter(bool hasAnim) { }

	public override void OnVehicleLeave() { }

	private bool TryGetVehicle(out HelicopterModel helicopterModel) { }

}

