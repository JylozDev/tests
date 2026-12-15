namespace UnityEngine;

[NativeHeader("Modules/Physics/Rigidbody.h")]
[RequireComponent(typeof(Transform))]
public class Rigidbody : Component
{

	public bool detectCollisions
	{
		 set { } //Length: 134
	}

	public bool isKinematic
	{
		 set { } //Length: 134
	}

	public Vector3 linearVelocity
	{
		 get { } //Length: 144
	}

	public float mass
	{
		 get { } //Length: 118
	}

	public Rigidbody() { }

	public Vector3 get_linearVelocity() { }

	private static void get_linearVelocity_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public float get_mass() { }

	private static float get_mass_Injected(IntPtr _unity_self) { }

	public void set_detectCollisions(bool value) { }

	private static void set_detectCollisions_Injected(IntPtr _unity_self, bool value) { }

	public void set_isKinematic(bool value) { }

	private static void set_isKinematic_Injected(IntPtr _unity_self, bool value) { }

}

