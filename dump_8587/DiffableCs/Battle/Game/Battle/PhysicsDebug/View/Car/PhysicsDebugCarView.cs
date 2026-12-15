namespace Game.Battle.PhysicsDebug.View.Car;

public class PhysicsDebugCarView : MonoBehaviour
{
	public Vector3 LinearVelocity; //Field offset: 0x20
	public float LinearVelocityMagnitude; //Field offset: 0x2C
	[Space]
	public Vector3 AngularVelocity; //Field offset: 0x30
	public Vector3 AngularVelocityAxis; //Field offset: 0x3C
	public float AngularVelocityMagnitude; //Field offset: 0x48
	[Space]
	public IDisposableContent<CarEntityView> CarEntityView; //Field offset: 0x50
	[Space]
	public PhysicsDebugTimeOffsetView TimeOffset; //Field offset: 0x58
	public PhysicsDebugDeadReckoningView DeadReckoning; //Field offset: 0x60
	[Space]
	public readonly PhysicsDebugCarWheelView[] Wheels; //Field offset: 0x68
	[Space]
	public PhysicsDebugManifoldData ManifoldsData; //Field offset: 0x70
	public readonly PhysicsDebugRaycastsModel WheelsRaycasts; //Field offset: 0x98
	public readonly PhysicsDebugManifoldPointsModel Manifolds; //Field offset: 0xA0

	public PhysicsDebugCarView() { }

	private void OnDrawGizmos() { }

}

