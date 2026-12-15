namespace DevToDev.Core.Internal.Restrictions;

internal class RestrictionsInjectModule : InjectModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IResolutionRoot, Validator> <>9__0_0; //Field offset: 0x8
		public static Func<IResolutionRoot, Bounder> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal Validator <Load>b__0_0(IResolutionRoot kernel) { }

		internal Bounder <Load>b__0_1(IResolutionRoot kernel) { }

	}


	public RestrictionsInjectModule() { }

	public virtual void Load() { }

}

