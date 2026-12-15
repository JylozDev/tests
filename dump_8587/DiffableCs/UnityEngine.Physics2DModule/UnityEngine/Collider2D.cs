namespace UnityEngine;

[NativeHeader("Modules/Physics2D/Public/Collider2D.h")]
[RequireComponent(typeof(Transform))]
[RequiredByNativeCode(Optional = True)]
public class Collider2D : Behaviour
{

	public Rigidbody2D attachedRigidbody
	{
		[NativeMethod("GetAttachedRigidbody_Binding")]
		 get { } //Length: 144
	}

	public Vector2 offset
	{
		 get { } //Length: 135
	}

	public int shapeCount
	{
		 get { } //Length: 118
	}

	public Collider2D() { }

	[NativeMethod("GetAttachedRigidbody_Binding")]
	public Rigidbody2D get_attachedRigidbody() { }

	private static IntPtr get_attachedRigidbody_Injected(IntPtr _unity_self) { }

	public Vector2 get_offset() { }

	private static void get_offset_Injected(IntPtr _unity_self, out Vector2 ret) { }

	public int get_shapeCount() { }

	private static int get_shapeCount_Injected(IntPtr _unity_self) { }

	[NativeMethod("GetShapeBounds_Binding")]
	public Bounds GetShapeBounds(List<Bounds> bounds, bool useRadii, bool useWorldSpace) { }

	private static void GetShapeBounds_Injected(IntPtr _unity_self, ref BlittableListWrapper bounds, bool useRadii, bool useWorldSpace, out Bounds ret) { }

	[NativeMethod("GetShapeHash_Binding")]
	public uint GetShapeHash() { }

	private static uint GetShapeHash_Injected(IntPtr _unity_self) { }

	public int GetShapes(PhysicsShapeGroup2D physicsShapeGroup) { }

	[NativeMethod("GetShapes_Binding")]
	private int GetShapes_Internal(ref GroupState physicsShapeGroupState, int shapeIndex, int shapeCount) { }

	private static int GetShapes_Internal_Injected(IntPtr _unity_self, ref GroupState physicsShapeGroupState, int shapeIndex, int shapeCount) { }

	public bool OverlapPoint(Vector2 point) { }

	private static bool OverlapPoint_Injected(IntPtr _unity_self, in Vector2 point) { }

}

