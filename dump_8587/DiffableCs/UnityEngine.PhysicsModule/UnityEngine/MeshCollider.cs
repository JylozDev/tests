namespace UnityEngine;

[NativeHeader("Modules/Physics/MeshCollider.h")]
[NativeHeader("Runtime/Graphics/Mesh/Mesh.h")]
[RequireComponent(typeof(Transform))]
public class MeshCollider : Collider
{

	public bool convex
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public MeshColliderCookingOptions cookingOptions
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public Mesh sharedMesh
	{
		 get { } //Length: 144
		 set { } //Length: 186
	}

	public MeshCollider() { }

	public bool get_convex() { }

	private static bool get_convex_Injected(IntPtr _unity_self) { }

	public MeshColliderCookingOptions get_cookingOptions() { }

	private static MeshColliderCookingOptions get_cookingOptions_Injected(IntPtr _unity_self) { }

	public Mesh get_sharedMesh() { }

	private static IntPtr get_sharedMesh_Injected(IntPtr _unity_self) { }

	public void set_convex(bool value) { }

	private static void set_convex_Injected(IntPtr _unity_self, bool value) { }

	public void set_cookingOptions(MeshColliderCookingOptions value) { }

	private static void set_cookingOptions_Injected(IntPtr _unity_self, MeshColliderCookingOptions value) { }

	public void set_sharedMesh(Mesh value) { }

	private static void set_sharedMesh_Injected(IntPtr _unity_self, IntPtr value) { }

}

