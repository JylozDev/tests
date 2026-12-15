namespace Game.Battle.Entities.Vehicles.Updaters;

public class VehicleSuspensionLimitCollisionUpdater : LODUpdater
{
	private readonly VehicleSuspensionLimitCollisionModel _suspensionLimitCollision; //Field offset: 0x18
	private readonly VehicleAxleClientModel _forwardAxle; //Field offset: 0x20
	private readonly VehicleAxleClientModel _backwardAxle; //Field offset: 0x28
	private readonly VehicleSuspensionSettingsModel _suspensionSettings; //Field offset: 0x30
	private readonly IPositionModel _vehiclePosition; //Field offset: 0x38
	private readonly float _suspensionLimitCollisionThreshold; //Field offset: 0x40
	private readonly bool _enableDebug; //Field offset: 0x44

	public VehicleSuspensionLimitCollisionUpdater(VehicleSuspensionLimitCollisionModel suspensionLimitCollision, VehicleAxleClientModel forwardAxle, VehicleAxleClientModel backwardAxle, VehicleSuspensionSettingsModel suspensionSettings, IPositionModel vehiclePosition, float suspensionLimitCollisionThreshold, bool enableDebug = false) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private ValueTuple<Boolean, Boolean> RecalculateSuspensionLimitCollisionState(bool prevLimitState) { }

}

