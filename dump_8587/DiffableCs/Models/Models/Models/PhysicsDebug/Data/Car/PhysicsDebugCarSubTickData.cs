namespace Models.Models.PhysicsDebug.Data.Car;

public class PhysicsDebugCarSubTickData
{
	public Vector3 PositionCoM; //Field offset: 0x10
	public Quaternion OrientationCoM; //Field offset: 0x1C
	public Vector3 LinearVelocity; //Field offset: 0x2C
	public Vector3 AngularVelocity; //Field offset: 0x38
	public int ManifoldsCount; //Field offset: 0x44
	public ManifoldPoint[] Manifolds; //Field offset: 0x48

	public PhysicsDebugCarSubTickData() { }

	public void Clear() { }

	public void CopyTo(PhysicsDebugCarSubTickData copy) { }

}

