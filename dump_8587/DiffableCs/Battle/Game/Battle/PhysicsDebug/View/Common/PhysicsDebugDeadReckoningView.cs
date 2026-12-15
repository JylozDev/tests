namespace Game.Battle.PhysicsDebug.View.Common;

public class PhysicsDebugDeadReckoningView : MonoBehaviour
{
	public int StateType; //Field offset: 0x20
	[Space]
	public float DefaultStatePositionError; //Field offset: 0x24
	public float DefaultStateRotationError; //Field offset: 0x28
	public float DefaultStateLinearVelocityError; //Field offset: 0x2C
	public float DefaultStateAngularVelocityError; //Field offset: 0x30
	[Space]
	public long ErrorStateErrorStartTs; //Field offset: 0x38
	public long ErrorStateErrorPredictionCoreTickIndex; //Field offset: 0x40
	public long ErrorStateErrorTimeLeft; //Field offset: 0x48
	[Space]
	public float ErrorWithCollisionStatePositionError; //Field offset: 0x50
	public float ErrorWithCollisionStateRotationError; //Field offset: 0x54
	public float ErrorWithCollisionStateLinearVelocityError; //Field offset: 0x58
	public float ErrorWithCollisionStateAngularVelocityError; //Field offset: 0x5C

	public PhysicsDebugDeadReckoningView() { }

}

