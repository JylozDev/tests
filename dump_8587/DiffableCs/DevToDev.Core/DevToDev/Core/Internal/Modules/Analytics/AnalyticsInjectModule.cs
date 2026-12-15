namespace DevToDev.Core.Internal.Modules.Analytics;

internal class AnalyticsInjectModule : InjectModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IResolutionRoot, QueueAnalyticsModule> <>9__0_0; //Field offset: 0x8
		public static Func<IResolutionRoot, RestrictionAnalyticsModule> <>9__0_1; //Field offset: 0x10
		public static Func<IResolutionRoot, LogicAnalyticsModule> <>9__0_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal QueueAnalyticsModule <Load>b__0_0(IResolutionRoot kernel) { }

		internal RestrictionAnalyticsModule <Load>b__0_1(IResolutionRoot kernel) { }

		internal LogicAnalyticsModule <Load>b__0_2(IResolutionRoot kernel) { }

	}


	public AnalyticsInjectModule() { }

	public virtual void Load() { }

}

