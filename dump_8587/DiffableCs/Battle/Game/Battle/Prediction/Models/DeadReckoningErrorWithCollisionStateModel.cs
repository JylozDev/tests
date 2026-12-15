namespace Game.Battle.Prediction.Models;

public class DeadReckoningErrorWithCollisionStateModel
{
	public Vector3 CenterOfMassPositionError; //Field offset: 0x10
	public Quaternion CenterOfMassOrientationError; //Field offset: 0x1C
	public Vector3 LinearVelocityError; //Field offset: 0x2C
	public Vector3 AngularVelocityError; //Field offset: 0x38

	public DeadReckoningErrorWithCollisionStateModel() { }

}

