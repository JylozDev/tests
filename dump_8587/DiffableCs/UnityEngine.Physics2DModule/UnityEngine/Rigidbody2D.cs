namespace UnityEngine;

[NativeHeader("Modules/Physics2D/Public/Rigidbody2D.h")]
[RequireComponent(typeof(Transform))]
public sealed class Rigidbody2D : Component
{

	public Vector2 linearVelocity
	{
		 get { } //Length: 135
	}

	public Matrix4x4 localToWorldMatrix
	{
		 get { } //Length: 154
	}

	public float mass
	{
		 get { } //Length: 118
	}

	public Rigidbody2D() { }

	public Vector2 get_linearVelocity() { }

	private static void get_linearVelocity_Injected(IntPtr _unity_self, out Vector2 ret) { }

	public Matrix4x4 get_localToWorldMatrix() { }

	private static void get_localToWorldMatrix_Injected(IntPtr _unity_self, out Matrix4x4 ret) { }

	public float get_mass() { }

	private static float get_mass_Injected(IntPtr _unity_self) { }

}

