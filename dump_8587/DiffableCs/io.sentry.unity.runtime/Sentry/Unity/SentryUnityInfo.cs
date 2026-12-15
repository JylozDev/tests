namespace Sentry.Unity;

public class SentryUnityInfo : ISentryUnityInfo
{
	private Il2CppMethods _il2CppMethods; //Field offset: 0x10

	public override bool IL2CPP
	{
		 get { } //Length: 3
	}

	public override Il2CppMethods Il2CppMethods
	{
		 get { } //Length: 5
	}

	public SentryUnityInfo() { }

	public override bool get_IL2CPP() { }

	public override Il2CppMethods get_Il2CppMethods() { }

	private static void il2cpp_free(IntPtr ptr) { }

	private static IntPtr il2cpp_gchandle_get_target(IntPtr gchandle) { }

	private static void il2cpp_native_stack_trace(IntPtr exc, out IntPtr addresses, out int numFrames, out IntPtr imageUUID, out IntPtr imageName) { }

	private static IntPtr Il2CppGcHandleGetTargetShim(IntPtr gchandle) { }

	[NullableContext(2)]
	private static void Il2CppNativeStackTraceShim(IntPtr exc, out IntPtr addresses, out int numFrames, out string imageUUID, out string imageName) { }

	[NullableContext(2)]
	private static string SanitizeDebugId(IntPtr debugIdPtr) { }

}

