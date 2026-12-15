namespace Game.Battle.PhysicsDebug.View.Helicopter;

public class PhysicsDebugHelicopterView : MonoBehaviour
{
	public Vector3 LinearVelocity; //Field offset: 0x20
	public float LinearVelocityMagnitude; //Field offset: 0x2C
	[Space]
	public Vector3 AngularVelocity; //Field offset: 0x30
	public Vector3 AngularVelocityAxis; //Field offset: 0x3C
	public float AngularVelocityMagnitude; //Field offset: 0x48
	[Space]
	public IDisposableContent<HelicopterEntityView> HelicopterEntityView; //Field offset: 0x50
	[Space]
	public PhysicsDebugTimeOffsetView TimeOffset; //Field offset: 0x58
	public PhysicsDebugDeadReckoningView DeadReckoning; //Field offset: 0x60
	[Space]
	public readonly PhysicsDebugHelicopterWheelView[] Wheels; //Field offset: 0x68
	public readonly PhysicsDebugRaycastsModel WheelsRaycasts; //Field offset: 0x70

	public PhysicsDebugHelicopterView() { }

	private void OnDrawGizmos() { }

}

