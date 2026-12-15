namespace Models.Models.PhysicsDebug.Data.Common;

public class PhysicsDebugDeadReckoningData
{
	public int StateType; //Field offset: 0x10
	public float DefaultStatePositionError; //Field offset: 0x14
	public float DefaultStateRotationError; //Field offset: 0x18
	public float DefaultStateLinearVelocityError; //Field offset: 0x1C
	public float DefaultStateAngularVelocityError; //Field offset: 0x20
	public long ErrorStateErrorStartTs; //Field offset: 0x28
	public long ErrorStateErrorPredictionCoreTickIndex; //Field offset: 0x30
	public long ErrorStateErrorTimeLeft; //Field offset: 0x38
	public float ErrorWithCollisionStatePositionError; //Field offset: 0x40
	public float ErrorWithCollisionStateRotationError; //Field offset: 0x44
	public float ErrorWithCollisionStateLinearVelocityError; //Field offset: 0x48
	public float ErrorWithCollisionStateAngularVelocityError; //Field offset: 0x4C

	public PhysicsDebugDeadReckoningData() { }

	public void Clear() { }

	public void CopyTo(PhysicsDebugDeadReckoningData copy) { }

}

