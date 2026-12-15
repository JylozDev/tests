namespace DevToDev.Core.Internal.Modules.UserCard;

internal class UserCardInjectModule : InjectModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IResolutionRoot, QueueUserCardModule> <>9__0_0; //Field offset: 0x8
		public static Func<IResolutionRoot, RestrictionUserCardModule> <>9__0_1; //Field offset: 0x10
		public static Func<IResolutionRoot, LogicUserCardModule> <>9__0_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal QueueUserCardModule <Load>b__0_0(IResolutionRoot kernel) { }

		internal RestrictionUserCardModule <Load>b__0_1(IResolutionRoot kernel) { }

		internal LogicUserCardModule <Load>b__0_2(IResolutionRoot kernel) { }

	}


	public UserCardInjectModule() { }

	public virtual void Load() { }

}

