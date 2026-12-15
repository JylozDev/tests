namespace Models.Models.PhysicsDebug.Data.Helicopter;

public class PhysicsDebugHelicopterSubTickData
{
	public Vector3 PositionCoM; //Field offset: 0x10
	public Quaternion OrientationCoM; //Field offset: 0x1C
	public Vector3 LinearVelocity; //Field offset: 0x2C
	public Vector3 AngularVelocity; //Field offset: 0x38

	public PhysicsDebugHelicopterSubTickData() { }

	public void Clear() { }

	public void CopyTo(PhysicsDebugHelicopterSubTickData copy) { }

}

