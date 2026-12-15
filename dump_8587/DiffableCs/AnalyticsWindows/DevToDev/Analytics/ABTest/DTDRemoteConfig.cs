namespace DevToDev.Analytics.ABTest;

public static class DTDRemoteConfig
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__10_0; //Field offset: 0x8
		public static Action <>9__19_0; //Field offset: 0x10
		public static Action <>9__24_0; //Field offset: 0x18
		public static Action <>9__25_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal void <CacheTestExperiment>b__19_0() { }

		internal void <InvalidateActiveConfig>b__25_0() { }

		internal void <NotifyOnDeleteExperimentConfig>b__10_0() { }

		internal void <ResetConfig>b__24_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public double value; //Field offset: 0x10

		public <>c__DisplayClass22_0() { }

		internal void <set_GroupDefinitionWaiting>b__0() { }

	}

	private static IDTDRemoteConfig platformConfig; //Field offset: 0x0
	private const double TIME_OFFSET = 0,5; //Field offset: 0x0
	private const double MIN_TIME = 1,5; //Field offset: 0x0
	private static DTDRemoteConfigCollection localConfig; //Field offset: 0x8
	private static double groupDefinitionWaiting; //Field offset: 0x10
	[CompilerGenerated]
	private static IDTDRemoteConfigListener <UserConfigListener>k__BackingField; //Field offset: 0x18
	private static bool cacheTestExperimentRequested; //Field offset: 0x20

	public static DTDRemoteConfigCollection Config
	{
		 get { } //Length: 79
	}

	public static Dictionary<String, Object> Defaults
	{
		 get { } //Length: 93
		 set { } //Length: 105
	}

	public static double GroupDefinitionWaiting
	{
		 get { } //Length: 80
		 set { } //Length: 234
	}

	internal static bool IsCacheTestExperimentRequested
	{
		internal get { } //Length: 79
	}

	internal static IDTDRemoteConfigListener UserConfigListener
	{
		[CompilerGenerated]
		internal get { } //Length: 79
		[CompilerGenerated]
		internal set { } //Length: 110
	}

	private static DTDRemoteConfig() { }

	public static void ApplyConfig() { }

	public static void CacheTestExperiment() { }

	public static DTDRemoteConfigCollection get_Config() { }

	public static Dictionary<String, Object> get_Defaults() { }

	public static double get_GroupDefinitionWaiting() { }

	internal static bool get_IsCacheTestExperimentRequested() { }

	[CompilerGenerated]
	internal static IDTDRemoteConfigListener get_UserConfigListener() { }

	public static void InvalidateActiveConfig() { }

	internal static void NotifyOnDeleteExperimentConfig() { }

	public static void ResetConfig() { }

	public static void set_Defaults(Dictionary<String, Object> value) { }

	public static void set_GroupDefinitionWaiting(double value) { }

	[CompilerGenerated]
	internal static void set_UserConfigListener(IDTDRemoteConfigListener value) { }

}

