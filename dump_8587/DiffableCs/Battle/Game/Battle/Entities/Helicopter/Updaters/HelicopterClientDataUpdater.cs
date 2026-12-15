namespace Game.Battle.Entities.Helicopter.Updaters;

public class HelicopterClientDataUpdater : IUpdater
{
	private readonly HelicopterModel _serverModel; //Field offset: 0x10
	private readonly HelicopterClientData _clientData; //Field offset: 0x18
	private readonly EntityDeadReckoningModel _deadReckoningModel; //Field offset: 0x20
	private readonly TimelineTimeOffsetModel _timeOffsetModel; //Field offset: 0x28

	public HelicopterClientDataUpdater(HelicopterModel serverModel, HelicopterClientData clientData, EntityDeadReckoningModel deadReckoningModel, TimelineTimeOffsetModel timeOffsetModel) { }

	public override void Update() { }

	private void UpdatePhysicsData(VehiclePhysicsDataModel physicsDataModel, VehicleTransformModel serverTransformModel, in Vector3 centerOfMassPosition, in Quaternion centerOfMassOrientation, in Vector3 linearVelocity, in Vector3 angularVelocity) { }

	private void UpdatePhysicsDataFromDeadReckoning(VehiclePhysicsDataModel physicsDataModel, VehicleTransformModel serverTransformModel, EntityDeadReckoningModel deadReckoningModel) { }

	private void UpdatePhysicsDataFromServer(VehiclePhysicsDataModel physicsDataModel, VehicleTransformModel serverTransformModel, VelocityModel serverLinearVelocity, VelocityModel serverAngularVelocity) { }

	private void UpdatePhysicsDataFromTimeline(VehiclePhysicsDataModel physicsDataModel, VehicleTransformModel serverTransformModel, in HelicopterTimelineData timelineData) { }

}

