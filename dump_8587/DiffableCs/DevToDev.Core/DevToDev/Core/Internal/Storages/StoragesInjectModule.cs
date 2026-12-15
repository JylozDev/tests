namespace DevToDev.Core.Internal.Storages;

internal sealed class StoragesInjectModule : InjectModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IResolutionRoot, Migrator> <>9__0_0; //Field offset: 0x8
		public static Func<IResolutionRoot, DbStorage> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal Migrator <Load>b__0_0(IResolutionRoot kernel) { }

		internal DbStorage <Load>b__0_1(IResolutionRoot kernel) { }

	}


	public StoragesInjectModule() { }

	public virtual void Load() { }

}

