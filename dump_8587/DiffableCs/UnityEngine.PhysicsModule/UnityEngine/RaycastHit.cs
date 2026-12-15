namespace UnityEngine;

[NativeHeader("Runtime/Interfaces/IPhysics.h")]
[NativeHeader("PhysicsScriptingClasses.h")]
[NativeHeader("Modules/Physics/RaycastHit.h")]
[UsedByNativeCode]
public struct RaycastHit
{
	[NativeName("point")]
	internal Vector3 m_Point; //Field offset: 0x0
	[NativeName("normal")]
	internal Vector3 m_Normal; //Field offset: 0xC
	[NativeName("faceID")]
	internal uint m_FaceID; //Field offset: 0x18
	[NativeName("distance")]
	internal float m_Distance; //Field offset: 0x1C
	[NativeName("uv")]
	internal Vector2 m_UV; //Field offset: 0x20
	[NativeName("collider")]
	internal EntityId m_Collider; //Field offset: 0x28

	public Collider collider
	{
		 get { } //Length: 158
	}

	public float distance
	{
		 get { } //Length: 8
		 set { } //Length: 6
	}

	public Vector3 normal
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public Vector3 point
	{
		 get { } //Length: 18
		 set { } //Length: 9314
	}

	public Rigidbody rigidbody
	{
		 get { } //Length: 259
	}

	public Transform transform
	{
		 get { } //Length: 223
	}

	public Collider get_collider() { }

	public float get_distance() { }

	public Vector3 get_normal() { }

	public Vector3 get_point() { }

	public Rigidbody get_rigidbody() { }

	public Transform get_transform() { }

	public void set_distance(float value) { }

	public void set_normal(Vector3 value) { }

	public void set_point(Vector3 value) { }

}

