namespace DevToDev.Analytics.UnityWrapper.Windows.Dependencies;

internal class DependenciesInjectModule : InjectModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IResolutionRoot, DefaultTransportClient> <>9__0_0; //Field offset: 0x8
		public static Func<IResolutionRoot, UnityWindowsMigrationReader> <>9__0_1; //Field offset: 0x10
		public static Func<IResolutionRoot, LifecycleProvider> <>9__0_2; //Field offset: 0x18
		public static Func<IResolutionRoot, DeviceProvider> <>9__0_3; //Field offset: 0x20
		public static Func<IResolutionRoot, DisplayProvider> <>9__0_4; //Field offset: 0x28
		public static Func<IResolutionRoot, StorageSettings> <>9__0_5; //Field offset: 0x30
		public static Func<IResolutionRoot, Database> <>9__0_6; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		internal DefaultTransportClient <Load>b__0_0(IResolutionRoot kernel) { }

		internal UnityWindowsMigrationReader <Load>b__0_1(IResolutionRoot kernel) { }

		internal LifecycleProvider <Load>b__0_2(IResolutionRoot kernel) { }

		internal DeviceProvider <Load>b__0_3(IResolutionRoot kernel) { }

		internal DisplayProvider <Load>b__0_4(IResolutionRoot kernel) { }

		internal StorageSettings <Load>b__0_5(IResolutionRoot kernel) { }

		internal Database <Load>b__0_6(IResolutionRoot kernel) { }

	}


	public DependenciesInjectModule() { }

	public virtual void Load() { }

}

