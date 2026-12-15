namespace DevToDev.Analytics.ABTest.Platform.Windows;

internal class ConfigListenerWrapper : IDTDRemoteConfigListener
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DTDRemoteConfigChangeKey, String> <>9__2_1; //Field offset: 0x8
		public static Func<DTDRemoteConfigChangeKey, DTDRemoteConfigSource> <>9__2_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <OnChanged>b__2_1(DTDRemoteConfigChangeKey key) { }

		internal DTDRemoteConfigSource <OnChanged>b__2_2(DTDRemoteConfigChangeKey key) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public DTDRemoteConfigUpdate update; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal void <OnChanged>b__0() { }

	}

	private static IDTDRemoteConfigListener internalListener; //Field offset: 0x0

	public ConfigListenerWrapper(IDTDRemoteConfigListener listener) { }

	private static DTDRemoteConfigSource ConvertSource(DTDRemoteConfigSource source) { }

	public override void OnChanged(DTDRemoteConfigUpdate update) { }

	public override void OnDeleteExperimentConfig() { }

}

