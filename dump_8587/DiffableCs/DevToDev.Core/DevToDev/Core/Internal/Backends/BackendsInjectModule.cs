namespace DevToDev.Core.Internal.Backends;

internal sealed class BackendsInjectModule : InjectModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IResolutionRoot, IHostResolver> <>9__0_0; //Field offset: 0x8
		public static Func<IResolutionRoot, Backend> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal IHostResolver <Load>b__0_0(IResolutionRoot _) { }

		internal Backend <Load>b__0_1(IResolutionRoot kernel) { }

	}


	public BackendsInjectModule() { }

	private static IHostResolver CreateHostResolver() { }

	public virtual void Load() { }

}

