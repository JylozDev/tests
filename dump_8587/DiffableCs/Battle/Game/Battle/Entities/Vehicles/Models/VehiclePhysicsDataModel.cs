namespace Game.Battle.Entities.Vehicles.Models;

public class VehiclePhysicsDataModel
{
	public Vector3 CenterOfMassPosition; //Field offset: 0x10
	public Quaternion CenterOfMassOrientation; //Field offset: 0x1C
	public Vector3 PivotPosition; //Field offset: 0x2C
	public Quaternion PivotOrientation; //Field offset: 0x38
	public Vector3 LinearVelocity; //Field offset: 0x48
	public Vector3 AngularVelocity; //Field offset: 0x54

	public VehiclePhysicsDataModel() { }

}

