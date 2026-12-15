namespace DevToDev.Core.External;

internal class CoreInjectModule : InjectModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IResolutionRoot, TaskQueue> <>9__0_0; //Field offset: 0x8
		public static Func<IResolutionRoot, TaskQueue> <>9__0_1; //Field offset: 0x10
		public static Func<IResolutionRoot, TaskQueue> <>9__0_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal TaskQueue <Load>b__0_0(IResolutionRoot kernel) { }

		internal TaskQueue <Load>b__0_1(IResolutionRoot kernel) { }

		internal TaskQueue <Load>b__0_2(IResolutionRoot kernel) { }

	}


	public CoreInjectModule() { }

	public virtual void Load() { }

}

