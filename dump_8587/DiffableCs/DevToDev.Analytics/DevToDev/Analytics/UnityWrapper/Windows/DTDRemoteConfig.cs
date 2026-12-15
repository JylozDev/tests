namespace DevToDev.Analytics.UnityWrapper.Windows;

public static class DTDRemoteConfig
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, ERemoteConfigSource>, DTDRemoteConfigChangeKey> <>9__27_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal DTDRemoteConfigChangeKey <NotifyListener>b__27_0(KeyValuePair<String, ERemoteConfigSource> x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public SemaphoreSlim semaphore; //Field offset: 0x10

		public <>c__DisplayClass22_0() { }

		internal void <WaitReadConfig>b__0() { }

	}

	private static readonly object concurrentQueue; //Field offset: 0x0
	private static DTDRemoteConfigCollection localConfig; //Field offset: 0x8
	private static IDictionary<String, Object> defaultFields; //Field offset: 0x10
	private static IDTDRemoteConfigListener remoteConfigListener; //Field offset: 0x18

	public static DTDRemoteConfigCollection Config
	{
		 get { } //Length: 729
	}

	public static IDictionary<String, Object> Defaults
	{
		 get { } //Length: 258
		 set { } //Length: 599
	}

	public static double GroupDefinitionWaiting
	{
		 get { } //Length: 73
		 set { } //Length: 89
	}

	public static double RemoteConfigWaiting
	{
		 get { } //Length: 73
		 set { } //Length: 89
	}

	private static DTDRemoteConfig() { }

	public static void ApplyConfig() { }

	private static DTDRemoteConfigCollection BuildLiveSnapshot() { }

	public static void CacheTestExperiment() { }

	private static DTDRemoteConfigCollection CloneConfig(DTDRemoteConfigCollection config) { }

	private static DTDRemoteConfigSource ConvertSource(ERemoteConfigSource source) { }

	private static void CopyDefaults(IDictionary<String, Object> data) { }

	public static DTDRemoteConfigCollection get_Config() { }

	public static IDictionary<String, Object> get_Defaults() { }

	public static double get_GroupDefinitionWaiting() { }

	public static double get_RemoteConfigWaiting() { }

	internal static string GetRemoteConfigDataInternal() { }

	internal static DTDRemoteConfigCollection GetRemoteConfigInternal() { }

	public static void InvalidateActiveConfig() { }

	private static void NotifyListener(IDictionary<String, ERemoteConfigSource> updatedKeys) { }

	private static void NotifyListenerOnDeleteExperiment() { }

	private static void ResetAndDeleteConfig() { }

	public static void ResetConfig() { }

	private static string SerializeConfigDict(IDictionary<String, RemoteConfigValue> config) { }

	private static string SerializeRemoteConfigData(DTDRemoteConfigCollection config) { }

	private static string SerializeTestExperimentData() { }

	public static void set_Defaults(IDictionary<String, Object> value) { }

	public static void set_GroupDefinitionWaiting(double value) { }

	public static void set_RemoteConfigWaiting(double value) { }

	internal static void SetRemoteConfigListener(IDTDRemoteConfigListener listener) { }

	private static void WaitReadConfig() { }

}

