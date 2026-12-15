namespace Game.Battle.Entities.Player.Updaters;

public class PlayerFollowVehicleCameraPositionUpdater : IUpdater
{
	private readonly IBattleCharacterStateModel _state; //Field offset: 0x10
	private readonly InVehicleModel _inVehicleModel; //Field offset: 0x18
	private readonly VehiclesClientModel _vehiclesModel; //Field offset: 0x20
	private readonly Transform _cameraFollowVehicle; //Field offset: 0x28
	private BattleCharacterState _oldState; //Field offset: 0x30
	private Vector3 _oldPositionVehicle; //Field offset: 0x34
	private Vector3 _localPositionOfVehicleCameraAfterWarp; //Field offset: 0x40
	private Matrix4x4 _rotationBeforeLeavingVehicle; //Field offset: 0x4C

	public PlayerFollowVehicleCameraPositionUpdater(IBattleCharacterStateModel state, InVehicleModel inVehicleModel, VehiclesClientModel vehiclesModel, Transform cameraFollowVehicle) { }

	private Matrix4x4 GetRotation(Transform transform) { }

	private Vector3 GetVehiclePivotPosition() { }

	public override void Update() { }

}

