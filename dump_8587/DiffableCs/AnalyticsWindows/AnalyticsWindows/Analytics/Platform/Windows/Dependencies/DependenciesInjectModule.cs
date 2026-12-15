namespace AnalyticsWindows.Analytics.Platform.Windows.Dependencies;

internal class DependenciesInjectModule : InjectModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IResolutionRoot, UnityApplicationProvider> <>9__0_0; //Field offset: 0x8
		public static Func<IResolutionRoot, AsyncOperationDispatcher> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal UnityApplicationProvider <Load>b__0_0(IResolutionRoot kernel) { }

		internal AsyncOperationDispatcher <Load>b__0_1(IResolutionRoot kernel) { }

	}


	public DependenciesInjectModule() { }

	public virtual void Load() { }

}

