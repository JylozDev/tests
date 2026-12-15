namespace DevToDev.Core.Internal.Migrations;

internal sealed class MigrationsInjectModule : InjectModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IResolutionRoot, SdkMigrationWriter> <>9__0_0; //Field offset: 0x8
		public static Func<IResolutionRoot, SdkMigration> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal SdkMigrationWriter <Load>b__0_0(IResolutionRoot kernel) { }

		internal SdkMigration <Load>b__0_1(IResolutionRoot kernel) { }

	}


	public MigrationsInjectModule() { }

	public virtual void Load() { }

}

