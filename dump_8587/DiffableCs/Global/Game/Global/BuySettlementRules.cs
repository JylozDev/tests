namespace Game.Global;

public static class BuySettlementRules
{
	[CompilerGenerated]
	private struct <Buy>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"success", "errorMessage"})]
		public AsyncBuilder<ValueTuple`2<Boolean, String>> <>t__builder; //Field offset: 0x8
		public IRoomConnection regionUserConnection; //Field offset: 0x10
		public SectorDescription sector; //Field offset: 0x18
		public SettlementDescription settlement; //Field offset: 0x20
		public string settlementName; //Field offset: 0x28
		public GlobalModel globalModel; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CheatBuy>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<IValue, IValue>> <>t__builder; //Field offset: 0x8
		public IRoomConnection regionUserConnection; //Field offset: 0x10
		public SectorDescription sector; //Field offset: 0x18
		public SettlementDescription settlement; //Field offset: 0x20
		public GlobalModel globalModel; //Field offset: 0x28
		public GlobalLocalizationKeys globalLocalizationKeys; //Field offset: 0x30
		public Text alreadyHasSameName; //Field offset: 0x38
		private object <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[AsyncStateMachine(typeof(<Buy>d__0))]
	public static IAwaiter<ValueTuple`2<Boolean, String>> Buy(SectorDescription sector, SettlementDescription settlement, string settlementName, IRoomConnection regionUserConnection, GlobalModel globalModel) { }

	[AsyncStateMachine(typeof(<CheatBuy>d__1))]
	public static IAwaiter<IEither`2<IValue, IValue>> CheatBuy(SectorDescription sector, SettlementDescription settlement, IRoomConnection regionUserConnection, GlobalModel globalModel, GlobalLocalizationKeys globalLocalizationKeys, Text alreadyHasSameName) { }

	private static void HandleResponse(IEither<IValue, IValue> response, GlobalModel globalModel, out string errorMessage) { }

}

