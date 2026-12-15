namespace Sentry.Unity.NativeUtils;

[Nullable(0)]
[NullableContext(1)]
public static class SentryPlatformServices
{
	[Nullable(2)]
	private static ISentryUnityInfo _unityInfo; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private static Action<SentryUnityOptions> <PlatformConfiguration>k__BackingField; //Field offset: 0x8

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public static Action<SentryUnityOptions> PlatformConfiguration
	{
		[CompilerGenerated]
		 get { } //Length: 55
		[CompilerGenerated]
		 set { } //Length: 86
	}

	public static ISentryUnityInfo UnityInfo
	{
		 get { } //Length: 141
		 set { } //Length: 81
	}

	public static void CollectMainThreadData() { }

	[CompilerGenerated]
	public static Action<SentryUnityOptions> get_PlatformConfiguration() { }

	public static ISentryUnityInfo get_UnityInfo() { }

	[CompilerGenerated]
	public static void set_PlatformConfiguration(Action<SentryUnityOptions> value) { }

	public static void set_UnityInfo(ISentryUnityInfo value) { }

}

