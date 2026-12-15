namespace Game.Battle.Entities.Player.Vehicle.Updaters;

public class DisableCameraCollisionWithPlayerVehicleUpdater : IUpdater
{
	private const string _armedVCam = "ArmedVCam"; //Field offset: 0x0
	private const string _carVCam = "CarVCam"; //Field offset: 0x0
	private readonly Dictionary<Int32, VehicleEntityView> _vehicleCollidersViews; //Field offset: 0x10
	private readonly InVehicleModel _inVehicleModel; //Field offset: 0x18
	private readonly CinemachineBrain _cinemachineBrain; //Field offset: 0x20
	private readonly float _blendDuration; //Field offset: 0x28
	private bool _inVehicle; //Field offset: 0x2C
	private int _vehicleId; //Field offset: 0x30
	private bool _switchingOnRequested; //Field offset: 0x34
	private float _switchingTimer; //Field offset: 0x38

	public DisableCameraCollisionWithPlayerVehicleUpdater(Dictionary<Int32, VehicleEntityView> vehicleCollidersViews, InVehicleModel inVehicleModel, CinemachineBrain cinemachineBrain) { }

	public override void Update() { }

}

