namespace DevToDev.Core.Internal.Managers;

internal class ManagersInjectModule : InjectModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IResolutionRoot, CoppaManager> <>9__0_0; //Field offset: 0x8
		public static Func<IResolutionRoot, StateManager> <>9__0_1; //Field offset: 0x10
		public static Func<IResolutionRoot, ABTestsManager> <>9__0_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal CoppaManager <Load>b__0_0(IResolutionRoot kernel) { }

		internal StateManager <Load>b__0_1(IResolutionRoot kernel) { }

		internal ABTestsManager <Load>b__0_2(IResolutionRoot kernel) { }

	}


	public ManagersInjectModule() { }

	public virtual void Load() { }

}

