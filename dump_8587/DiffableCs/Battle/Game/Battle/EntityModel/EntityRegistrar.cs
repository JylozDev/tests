namespace Game.Battle.EntityModel;

public static class EntityRegistrar
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ITargetSubsystem targetSubsystem; //Field offset: 0x10
		public ITargetObject targetObject; //Field offset: 0x18
		public ITargetProvider targetProvider; //Field offset: 0x20

		public <>c__DisplayClass2_0() { }

		internal void <RegisterInTargetSubsystem>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public BattleModel battleModel; //Field offset: 0x10
		public ITargetObject targetObject; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal void <RegisterPingMarkerColliders>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public BattleModel battleModel; //Field offset: 0x10
		public ITargetObject targetObject; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal void <RegisterTargetHintObject>b__0() { }

	}


	public static void Register(string id, BattleModel battleModel, ITargetProvider targetProvider, ITargetObject targetObject, ITargetSubsystem targetSubsystem, bool isDynamic, PingMarkTypeDescription pingMarkType, IRegisterDisposable registerDisposable) { }

	public static void RegisterInTargetSubsystem(string id, ITargetProvider targetProvider, ITargetObject targetObject, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable) { }

	public static void RegisterPingMarkerColliders(BattleModel battleModel, PingMarkTypeDescription pingMarkType, ITargetObject targetObject, IRegisterDisposable registerDisposable) { }

	public static void RegisterTargetHintObject(BattleModel battleModel, ITargetObject targetObject, bool isDynamic, IRegisterDisposable registerDisposable) { }

	public static void SetNameIfEmpty(ITargetObject targetObject, LocalizedString name) { }

}

