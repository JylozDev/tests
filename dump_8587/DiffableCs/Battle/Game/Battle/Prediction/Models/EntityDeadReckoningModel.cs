namespace Game.Battle.Prediction.Models;

public class EntityDeadReckoningModel
{
	public DeadReckoningStateType StateType; //Field offset: 0x10
	public Vector3 CenterOfMassPosition; //Field offset: 0x14
	public Quaternion CenterOfMassOrientation; //Field offset: 0x20
	public Vector3 LinearVelocity; //Field offset: 0x30
	public Vector3 AngularVelocity; //Field offset: 0x3C
	public readonly DeadReckoningDefaultStateModel DefaultState; //Field offset: 0x48
	public readonly DeadReckoningErrorStateModel ErrorState; //Field offset: 0x50
	public readonly DeadReckoningErrorWithCollisionStateModel ErrorWithCollisionState; //Field offset: 0x58

	public EntityDeadReckoningModel() { }

}

