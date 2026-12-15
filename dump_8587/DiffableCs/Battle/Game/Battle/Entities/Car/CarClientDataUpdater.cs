namespace Game.Battle.Entities.Car;

public class CarClientDataUpdater : IUpdater
{
	private readonly CarModel _serverModel; //Field offset: 0x10
	private readonly CarClientData _clientData; //Field offset: 0x18
	private readonly EntityDeadReckoningModel _deadReckoningModel; //Field offset: 0x20
	private readonly TimelineTimeOffsetModel _timeOffsetModel; //Field offset: 0x28
	private readonly TimeModel _time; //Field offset: 0x30
	private readonly IDataModel _dataModel; //Field offset: 0x38

	public CarClientDataUpdater(CarModel serverModel, CarClientData clientData, EntityDeadReckoningModel deadReckoningModel, TimelineTimeOffsetModel timeOffsetModel, TimeModel time, IDataModel dataModel) { }

	public override void Update() { }

	private void UpdateBurnout(CarClientData clientData, bool isBurnout) { }

	private void UpdateBurnoutFromServer(CarClientData clientData, IPrimitiveModel<Boolean> burnout) { }

	private void UpdateBurnoutFromTimeline(CarClientData clientData, in CarTimelineTickData timelineTickData) { }

	private void UpdateInputDataFromServer(CarDescription description, CarDriveInputModel driveInput, CarHandBrakeInputModel handBrakeInput, CarBurnoutInputModel burnoutInput, VehiclePhysicsDataModel physicsDataModel, IPrimitiveModel<CarMoveInputDescription> serverMoveInput, IPrimitiveModel<Boolean> serverHandBrake) { }

	private void UpdatePhysicsData(VehiclePhysicsDataModel physicsDataModel, VehicleTransformModel serverTransformModel, in Vector3 centerOfMassPosition, in Quaternion centerOfMassOrientation, in Vector3 linearVelocity, in Vector3 angularVelocity) { }

	private void UpdatePhysicsDataFromDeadReckoning(VehiclePhysicsDataModel physicsDataModel, VehicleTransformModel serverTransformModel, EntityDeadReckoningModel deadReckoningModel) { }

	private void UpdatePhysicsDataFromServer(VehiclePhysicsDataModel physicsDataModel, VehicleTransformModel serverTransformModel, VelocityModel serverLinearVelocity, VelocityModel serverAngularVelocity) { }

	private void UpdatePhysicsDataFromTimeline(VehiclePhysicsDataModel physicsDataModel, VehicleTransformModel serverTransformModel, in CarTimelineSubTickData timelineSubTickData) { }

	private void UpdateSteeringFromServer(CarClientData clientData, CarSteeringModel steering) { }

	private void UpdateSteeringFromTimeline(CarClientData clientData, in CarTimelineTickData timelineTickData) { }

	private void UpdateWarpedState(CarClientData clientData, bool isWarped) { }

	private void UpdateWarpedStateFromServer(CarClientData clientData, IPrimitiveModel<Boolean> isWarped) { }

	private void UpdateWarpedStateFromTimeline(CarClientData clientData, in CarTimelineTickData timelineTickData) { }

	private void UpdateWheelsStateFromServer(CarClientData clientData, ICarWheelsModel serverWheels) { }

	private void UpdateWheelsStateFromTimeline(CarClientData clientData, in CarTimelineTickData timelineTickData, ICarWheelsModel serverWheels) { }

	private void UpdateWheelStateFromServer(CarWheelClientData clientData, ICarWheelModel serverWheel) { }

	private void UpdateWheelStateFromTimeline(CarWheelClientData clientData, in CarWheelTimelineTickData timelineTickData, VehicleWheelDescription wheelDescription) { }

}

