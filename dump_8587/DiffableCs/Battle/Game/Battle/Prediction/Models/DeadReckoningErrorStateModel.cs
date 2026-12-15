namespace Game.Battle.Prediction.Models;

public class DeadReckoningErrorStateModel
{
	public long ErrorStartTs; //Field offset: 0x10
	public Vector3 ErrorStartCenterOfMassPosition; //Field offset: 0x18
	public Quaternion ErrorStartCenterOfMassOrientation; //Field offset: 0x24
	public Vector3 ErrorStartLinearVelocity; //Field offset: 0x34
	public Vector3 ErrorStartAngularVelocity; //Field offset: 0x40
	public long ErrorPredictionCoreTickIndex; //Field offset: 0x50
	public Vector3 ErrorFirstPredictionCenterOfMassPosition; //Field offset: 0x58
	public Quaternion ErrorFirstPredictionCenterOfMassOrientation; //Field offset: 0x64
	public Vector3 ErrorFirstPredictionLinearVelocity; //Field offset: 0x74
	public Vector3 ErrorFirstPredictionAngularVelocity; //Field offset: 0x80

	public DeadReckoningErrorStateModel() { }

}

