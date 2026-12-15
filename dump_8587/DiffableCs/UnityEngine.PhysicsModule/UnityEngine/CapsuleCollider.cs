namespace UnityEngine;

[NativeHeader("Modules/Physics/CapsuleCollider.h")]
[RequireComponent(typeof(Transform))]
public class CapsuleCollider : Collider
{

	public Vector3 center
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public int direction
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public float height
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float radius
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public CapsuleCollider() { }

	public Vector3 get_center() { }

	private static void get_center_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public int get_direction() { }

	private static int get_direction_Injected(IntPtr _unity_self) { }

	public float get_height() { }

	private static float get_height_Injected(IntPtr _unity_self) { }

	public float get_radius() { }

	private static float get_radius_Injected(IntPtr _unity_self) { }

	public void set_center(Vector3 value) { }

	private static void set_center_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_direction(int value) { }

	private static void set_direction_Injected(IntPtr _unity_self, int value) { }

	public void set_height(float value) { }

	private static void set_height_Injected(IntPtr _unity_self, float value) { }

	public void set_radius(float value) { }

	private static void set_radius_Injected(IntPtr _unity_self, float value) { }

}

