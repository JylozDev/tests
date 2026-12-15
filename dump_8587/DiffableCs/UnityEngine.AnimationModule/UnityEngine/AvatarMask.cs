namespace UnityEngine;

[MovedFrom(True, "UnityEditor.Animations", "UnityEditor", null)]
[NativeHeader("Modules/Animation/AvatarMask.h")]
[NativeHeader("Modules/Animation/ScriptBindings/Animation.bindings.h")]
[UsedByNativeCode]
public sealed class AvatarMask : object
{

	internal bool hasFeetIK
	{
		internal get { } //Length: 118
	}

	[Obsolete("AvatarMask.humanoidBodyPartCount is deprecated, use AvatarMaskBodyPart.LastBodyPart instead.")]
	public int humanoidBodyPartCount
	{
		 get { } //Length: 8
	}

	public int transformCount
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public AvatarMask() { }

	public void AddTransformPath(Transform transform, bool recursive) { }

	public void AddTransformPath(Transform transform) { }

	private static void AddTransformPath_Injected(IntPtr _unity_self, IntPtr transform, bool recursive) { }

	internal void Copy(AvatarMask other) { }

	internal bool get_hasFeetIK() { }

	private static bool get_hasFeetIK_Injected(IntPtr _unity_self) { }

	public int get_humanoidBodyPartCount() { }

	public int get_transformCount() { }

	private static int get_transformCount_Injected(IntPtr _unity_self) { }

	[NativeMethod("GetBodyPart")]
	public bool GetHumanoidBodyPartActive(AvatarMaskBodyPart index) { }

	private static bool GetHumanoidBodyPartActive_Injected(IntPtr _unity_self, AvatarMaskBodyPart index) { }

	public bool GetTransformActive(int index) { }

	public string GetTransformPath(int index) { }

	private static void GetTransformPath_Injected(IntPtr _unity_self, int index, out ManagedSpanWrapper ret) { }

	private float GetTransformWeight(int index) { }

	private static float GetTransformWeight_Injected(IntPtr _unity_self, int index) { }

	[FreeFunction("AnimationBindings::CreateAvatarMask")]
	private static void Internal_Create(AvatarMask self) { }

	public void RemoveTransformPath(Transform transform) { }

	public void RemoveTransformPath(Transform transform, bool recursive) { }

	private static void RemoveTransformPath_Injected(IntPtr _unity_self, IntPtr transform, bool recursive) { }

	public void set_transformCount(int value) { }

	private static void set_transformCount_Injected(IntPtr _unity_self, int value) { }

	[NativeMethod("SetBodyPart")]
	public void SetHumanoidBodyPartActive(AvatarMaskBodyPart index, bool value) { }

	private static void SetHumanoidBodyPartActive_Injected(IntPtr _unity_self, AvatarMaskBodyPart index, bool value) { }

	public void SetTransformActive(int index, bool value) { }

	public void SetTransformPath(int index, string path) { }

	private static void SetTransformPath_Injected(IntPtr _unity_self, int index, ref ManagedSpanWrapper path) { }

	private void SetTransformWeight(int index, float weight) { }

	private static void SetTransformWeight_Injected(IntPtr _unity_self, int index, float weight) { }

}

