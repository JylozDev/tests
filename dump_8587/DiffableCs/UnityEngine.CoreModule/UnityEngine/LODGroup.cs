namespace UnityEngine;

[NativeHeader("Runtime/Graphics/LOD/LODGroupManager.h")]
[NativeHeader("Runtime/Graphics/LOD/LODGroup.h")]
[NativeHeader("Runtime/Graphics/LOD/LODUtility.h")]
[StaticAccessor("GetLODGroupManager()", StaticAccessorType::Dot (0))]
public class LODGroup : Component
{

	public bool animateCrossFading
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	[StaticAccessor("GetLODGroupManager()")]
	public static float crossFadeAnimationDuration
	{
		 get { } //Length: 42
		 set { } //Length: 58
	}

	public bool enabled
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public LODFadeMode fadeMode
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public bool lastLODBillboard
	{
		[NativeMethod("GetLastLODIsBillboard")]
		 get { } //Length: 118
		[NativeMethod("SetLastLODIsBillboard")]
		 set { } //Length: 134
	}

	public Vector3 localReferencePoint
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public int lodCount
	{
		[NativeMethod("GetLODCount")]
		 get { } //Length: 118
	}

	public float size
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	internal Vector3 worldReferencePoint
	{
		internal get { } //Length: 144
	}

	public LODGroup() { }

	[FreeFunction("ForceLODLevel", HasExplicitThis = True)]
	public void ForceLOD(int index) { }

	private static void ForceLOD_Injected(IntPtr _unity_self, int index) { }

	public bool get_animateCrossFading() { }

	private static bool get_animateCrossFading_Injected(IntPtr _unity_self) { }

	public static float get_crossFadeAnimationDuration() { }

	public bool get_enabled() { }

	private static bool get_enabled_Injected(IntPtr _unity_self) { }

	public LODFadeMode get_fadeMode() { }

	private static LODFadeMode get_fadeMode_Injected(IntPtr _unity_self) { }

	[NativeMethod("GetLastLODIsBillboard")]
	public bool get_lastLODBillboard() { }

	private static bool get_lastLODBillboard_Injected(IntPtr _unity_self) { }

	public Vector3 get_localReferencePoint() { }

	private static void get_localReferencePoint_Injected(IntPtr _unity_self, out Vector3 ret) { }

	[NativeMethod("GetLODCount")]
	public int get_lodCount() { }

	private static int get_lodCount_Injected(IntPtr _unity_self) { }

	public float get_size() { }

	private static float get_size_Injected(IntPtr _unity_self) { }

	internal Vector3 get_worldReferencePoint() { }

	private static void get_worldReferencePoint_Injected(IntPtr _unity_self, out Vector3 ret) { }

	[FreeFunction("GetLODs_Binding", HasExplicitThis = True)]
	public LOD[] GetLODs() { }

	private static LOD[] GetLODs_Injected(IntPtr _unity_self) { }

	[FreeFunction("UpdateLODGroupBoundingBox", HasExplicitThis = True)]
	public void RecalculateBounds() { }

	private static void RecalculateBounds_Injected(IntPtr _unity_self) { }

	public void set_animateCrossFading(bool value) { }

	private static void set_animateCrossFading_Injected(IntPtr _unity_self, bool value) { }

	public static void set_crossFadeAnimationDuration(float value) { }

	public void set_enabled(bool value) { }

	private static void set_enabled_Injected(IntPtr _unity_self, bool value) { }

	public void set_fadeMode(LODFadeMode value) { }

	private static void set_fadeMode_Injected(IntPtr _unity_self, LODFadeMode value) { }

	[NativeMethod("SetLastLODIsBillboard")]
	public void set_lastLODBillboard(bool value) { }

	private static void set_lastLODBillboard_Injected(IntPtr _unity_self, bool value) { }

	public void set_localReferencePoint(Vector3 value) { }

	private static void set_localReferencePoint_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_size(float value) { }

	private static void set_size_Injected(IntPtr _unity_self, float value) { }

	[FreeFunction("SetLODs_Binding", HasExplicitThis = True)]
	public void SetLODs(LOD[] lods) { }

	[Obsolete("Use SetLODs instead.")]
	public void SetLODS(LOD[] lods) { }

	private static void SetLODs_Injected(IntPtr _unity_self, LOD[] lods) { }

}

