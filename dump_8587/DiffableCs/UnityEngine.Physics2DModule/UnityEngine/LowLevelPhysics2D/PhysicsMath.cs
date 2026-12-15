namespace UnityEngine.LowLevelPhysics2D;

[IsReadOnly]
public struct PhysicsMath
{

	public static Quaternion AngularVelocityToQuaternion(float angularVelocity, float deltaTime, TransformPlane transformPlane) { }

	public static float Atan2(float y, float x) { }

	public static Vector3 Swizzle(Vector3 position, TransformPlane transformPlane = 0) { }

	public static Vector3 ToPosition3D(Vector2 position, Vector3 reference, TransformPlane transformPlane = 0) { }

	public static float ToRotation2D(Quaternion quaternion, TransformPlane transformPlane = 0) { }

	public static Quaternion ToRotationFast3D(float angle, TransformPlane transformPlane = 0) { }

	public static Quaternion ToRotationSlow3D(float angle, Quaternion reference, TransformPlane transformPlane = 0) { }

}

