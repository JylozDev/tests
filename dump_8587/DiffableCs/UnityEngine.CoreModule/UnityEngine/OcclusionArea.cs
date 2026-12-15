namespace UnityEngine;

[NativeHeader("Runtime/Camera/OcclusionArea.h")]
public sealed class OcclusionArea : Component
{

	public Vector3 center
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public Vector3 size
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public OcclusionArea() { }

	public Vector3 get_center() { }

	private static void get_center_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public Vector3 get_size() { }

	private static void get_size_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public void set_center(Vector3 value) { }

	private static void set_center_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_size(Vector3 value) { }

	private static void set_size_Injected(IntPtr _unity_self, in Vector3 value) { }

}

